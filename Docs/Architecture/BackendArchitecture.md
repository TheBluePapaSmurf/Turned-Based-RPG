# Backendarchitectuur — Soul Casters

## 1. Doel en status

Dit document beschrijft de doelarchitectuur voor accounts, cloudprogressie,
economy, shop, summoning en asynchrone Arena-PvP. Het is verdiepende
projectdocumentatie; afdwingbare mapregels staan in de relevante
`AGENTS.md`-bestanden.

Vaste besluiten:

- Supabase PostgreSQL is vanaf dag één de enige online database.
- Supabase Edge Functions vormen de vertrouwde backendgrens voor waardevolle
  mutaties en externe providerintegraties.
- De Unity-client is niet vertrouwd.
- Easy Save 3 is lokale cache en opslag voor device-instellingen, geen
  economy- of accountautoriteit.
- SQLite wordt niet meegenomen in het nieuwe project, ook niet als fallback,
  testdatabase of tijdelijk prototype.

## 2. Fysieke en logische grenzen

| Gebied | Locatie | Verantwoordelijkheid |
| --- | --- | --- |
| Unity-client | `Assets/_SoulCasters/` | Presentatie, input, lokale speluitvoering, cache en servercommands |
| Backend | `supabase/functions/` | Auth, autorisatie, use-cases, providerintegraties en orchestratie |
| Database | `supabase/migrations/` | Schema, integriteit, RLS, atomische writes en read models |

De grens is bewust hard:

- de client bevat geen SQL, databaseconnection strings of serversecrets;
- Edge Functions bevatten geen Unity-code en lezen geen Unity-assets;
- migrations bevatten geen HTTP- of presentatiecode;
- transport-DTO's worden niet als domeinmodel hergebruikt;
- de officiële staat wordt niet door lokale clientdata overschreven.

### 2.1 Dependencyrichting

Binnen een Edge Function stroomt de afhankelijkheid als volgt:

```text
HTTP entrypoint -> use-case -> port -> provider/database adapter
                         |
                         -> pure policy/domain helpers
```

Het entrypoint kent het transport. De use-case kent de spel- en
economyvoorwaarden. Een adapter kent Supabase of een aankoopprovider. De
businesslogica kent geen HTTP-headers, SDK-responseobjecten of SQL-rijen.

## 3. Vertrouwensmodel

Alles uit de Unity-client is onbetrouwbare invoer, ook wanneer de app niet
gemodificeerd lijkt. Dit geldt voor:

- account- of player-ID's;
- currency- en inventorytotalen;
- prices, rewards en productinhoud;
- Soul-, fragment- en summonresultaten;
- campaignclaims en completiontijd;
- Arena-teams, uitslagen, rank en MMR;
- deviceklok, locale en clientversie;
- receipts en providerstatussen.

Een JWT bewijst een identiteit, maar niet dat iedere gevraagde handeling is
toegestaan. De backend voert na authenticatie altijd use-caseautorisatie en
statevalidatie uit.

### 3.1 Autoriteitsmatrix

| Data | Officiële bron | Clientgebruik |
| --- | --- | --- |
| Account, Soulcasterprofiel, Soulcasterlevel/XP, zes Gem Slots en accountlevel/unlocks | Supabase | Cache en weergave |
| Gesynchroniseerde campaignprogressie | Supabase | Offline events aanbieden |
| Premium currency en Soul Coins | Supabase | Alleen bevestigd saldo tonen |
| Souls, Soul-progressie, Soul Fragments, Gems en beschermde inventory/uitrusting | Supabase | Read model cachen |
| Purchases | Supabase + gevalideerde providertransactie | Intentie indienen |
| Campaignrewards | Supabase na geldige deterministische serverreplay | Ticket en beslis-/QTE-transcript aanbieden |
| Summonresultaat en duplicate-conversie | Server | Animatie van resultaat tonen |
| Daily rewards en timers | Server-/databasetijd | Countdown als indicatie |
| Arena wins/losses, rank en MMR | Supabase | Stand en historie tonen |
| Audio, video, controls en accessibility | Easy Save 3 | Lokaal lezen/schrijven |
| Tijdelijke offline campaignvoortgang | Easy Save 3 pending queue | Claim indienen bij sync |

## 4. Backendmodules

Organiseer code per bounded context. De precieze endpoints volgen het GDD,
maar minimaal zijn deze verantwoordelijkheden gescheiden:

| Module | Verantwoordelijkheid |
| --- | --- |
| Accounts | Profiel, accountkoppeling, sessiegerelateerde use-cases |
| Progression | Accountlevel, unlocks en gevalideerde campaignprogressie |
| Economy | Balances, ledgers, kosten en beloningen |
| Souls | Eén SoulInstance per SoulData/account, Soul Fragments, levels, evolutionstate, skillgrades en collectie |
| Inventory | Bezit en mutaties van items met duidelijke ownership |
| Gems | Unieke GemInstances, slots, sets, upgrades, equip, lock, sell en pending overflow |
| Purchases | Receiptvalidatie, productsnapshot en eenmalige toekenning |
| Summoning | Bannerregels, kosten, server-roll en duplicate-conversie |
| Rewards | Campaigntickets/replay/grants, pending delivery, daily claims, cooldowns, limieten en servertijd |
| Arena | Defense team, matchmaking/read models, uitslagverificatie en MMR |
| ServerConfig | Versies voor shop, summoning, rewards, Arena en clientcompatibiliteit |

Maak geen generieke CRUD-backend waarmee iedere tabel willekeurig kan worden
gelezen of geschreven. Iedere mutatie bestaat omdat een expliciete use-case die
nodig heeft.

### 4.1 Versieerbare serverconfiguratie

Shop-, summon-, reward-, replayprotocol-, Arena- en minimumclientregels komen uit
server-authoritative, immutable configuratieversies. Iedere versie heeft
minimaal een unieke ID, status en servertijdvenster.

- Een purchase, summon, rewarddragende campaignattempt of Arena-match legt bij de start zijn geldige
  configuratieversie vast en wisselt niet halverwege.
- Alleen bevoegde rollen activeren staging- of productieconfiguratie.
- Activatie vereist schema-, referentie- en omgevingsvalidatie.
- Rollback activeert een eerder gevalideerde versie en verandert geen reeds
  bevestigde transacties of resultaten.
- Een incompatibele of niet meer ondersteunde client krijgt een stabiele
  update-required response en mag geen waardevolle write uitvoeren.
- Concrete pools, kansen, prices, limieten, seizoenen en minimumversies blijven
  open projectbesluiten totdat zij zijn goedgekeurd; Codex verzint ze niet.

## 5. Waardevolle mutaties

### 5.1 Standaardprotocol

Voor economy, purchases, summoning, rewards en Arena:

1. De client maakt een unieke `operationId`.
2. De client stuurt een intentie en de contractversie.
3. De Edge Function verifieert de JWT en haalt de actor daaruit.
4. De Function valideert het requestschema en de use-case.
5. Eén databaseoperatie vergrendelt of controleert de actuele state, berekent
   de uitkomst en schrijft alle wijzigingen atomisch.
6. Een idempotencyrecord bindt actor, use-case, operation-ID en canonieke
   payloadhash aan de definitieve uitkomst.
7. De Function retourneert een klein confirmed-resultaat met nieuwe revision.
8. De client haalt zo nodig het authoritative read model opnieuw op.

Een timeout betekent `unknown`, niet `failed`. De client herhaalt dezelfde
operatie met dezelfde operation-ID totdat een definitieve uitkomst bekend is.
Dezelfde ID met een gewijzigde payload wordt geweigerd. De bewaartermijn per
operationtype is versieerbare projectconfiguratie en dekt minimaal de
goedgekeurde retry- en reconciliatieperiode.

### 5.2 Economy

- Bewaar balances als integers met minimum- en maximumconstraints.
- Gebruik geen floating point voor currency of aantallen.
- Leg iedere waardevolle wijziging auditbaar vast met reden, operation-ID,
  actor, delta en servertijd.
- Een saldo mag nooit onder nul komen, ook niet bij gelijktijdige requests.
- De database, niet de clientcache, beslist of voldoende saldo bestaat.
- Een gecachte productprijs is nooit beslissend; gebruik de actuele
  serverconfiguratie of een server-side productsnapshot.

### 5.3 Aankopen

- Valideer provider, omgeving, app/bundle-ID, product-ID, aankoopstatus en
  accountbinding waar de provider dit ondersteunt.
- Ken alleen het server-side bekende product en de server-side bekende
  beloning toe.
- Bewaar de providertransactie-ID uniek binnen zijn volledige provider- en
  appscope.
- Een reeds verwerkte transactie retourneert hetzelfde resultaat en kent niets
  opnieuw toe.
- Log geen volledige receipt.
- Herstelbare providerfouten leveren geen definitieve afwijzing op.
- Pending, geannuleerde, terugbetaalde, ingetrokken en herstelde transacties
  hebben expliciete statussen en use-cases met audittrail.

### 5.4 Summoning

- Summoning vereist een permanent account; een guest of lokale cache kan geen
  officiële summon starten of resultaat creëren.
- De server valideert banner, beschikbaarheid, kosten en limieten.
- De server bepaalt randomness en pity-/garantieregels.
- Een summonbatch is één atomaire operatie: kosten, draws, Soul ownership,
  fragments, pitystate en ledger worden samen verwerkt.
- Per account en `SoulData` bestaat maximaal één `SoulInstance`. Een eerste
  verkrijging creëert die instance; een duplicate volgt in dezelfde transactie
  de geconfigureerde fragmentconversie.
- Bewaar voldoende auditdata om een betwiste uitkomst te onderzoeken zonder
  geheime randomdetails aan de client bloot te stellen.
- De client ontvangt alleen het definitieve resultaat en speelt daarna de
  presentatie af.

### 5.5 Wave-3 Souls, Soulcaster en Gems

- `SoulData`-catalogusrijen zijn immutable binnen een gepubliceerde
  catalogrelease en staan los van account-owned `SoulInstance`-rijen.
- Een unieke databaseconstraint op account plus `SoulData` dwingt de
  one-instance-invariant af, ook bij gelijktijdige summon- en fragmentunlock.
- De Soulcaster heeft een eigen progressionrecord met level 1 t/m 40, XP en
  zes Gem Slot-koppelingen. Soul-rarity, stars, fragments, evolutie,
  duplicate-conversie en Soul-skillgrades accepteren geen Soulcastertarget.
- Gemownership, bearer, slot, upgrade, lock en sell worden server-side opnieuw
  gevalideerd. Een Gem kan maximaal één bearer/slot hebben; Replace wijzigt
  remove, kosten en equip atomisch.
- De tijdelijke Wave-3-Gempolicies, Gem Set-namen en Set Bonus-regels staan in
  GDD v1.2 en ADR-0009. De servercatalogus versieert deze regels en de client
  kan kansen, costs, rolls, stats of Set Bonus-uitkomsten niet kiezen.
- De voor Wave 3 benodigde resourcebalances en private ledgerregels zijn
  gerichte technische afhankelijkheden. Zij vormen geen generieke CRUD-
  economy en voltooien `ECO-001` niet.

### 5.6 Campaign encounterrewards

- `begin encounter` geeft uitsluitend aan een permanent account een immutable,
  accountgebonden attempt ticket. Het ticket bevriest encounter, team,
  relevante revisions, seed, rules-, catalog- en rewardversies plus een
  integriteitshash.
- `complete encounter` accepteert geen outcome of rewardtotalen. De payload
  bevat uitsluitend geordende spelerbeslissingen en QTE-timing/input.
- De vertrouwde backend voert het gedeelde deterministic-replayprotocol uit en
  leidt AI, RNG, outcome en rewards zelf af. Alleen een gereplayde Victory kan
  een granttransactie starten.
- De harde protocolgrenzen zijn 128 rondes, 1024 globale acties,
  512 spelerbeslissingen, 512 QTE-events en 256 KiB payload. Divergentie,
  een ongeldige hash of grensoverschrijding levert `pending_review` en geen grant.
- Ticketconsumptie, first-clear, XP, resourceledger, fragments, unieke Gems en
  pending delivery committen in één idempotente databaseoperatie. Dezelfde
  operation-ID en payload leveren dezelfde status; een gewijzigde payload
  wordt geweigerd.
- Voor offline campaignplay mag een account maximaal drie ongebruikte tickets
  per encounter/team/contentrelease hebben. Een ticket verloopt na zeven dagen
  en kan nooit als Arena-ticket worden gebruikt.
- Een replay-enginefoundation, seedcompatibiliteit of gedeeltelijke simulator
  is geen volledige parityclaim. Tot de hele resolver en alle failurecases
  end-to-end zijn bewezen, blijft de officiële rewardgrant evidence Pending.

### 5.7 Arena

Asynchrone Arena is server-authoritative, maar de precieze validatiestrategie
moet vóór implementatie in een ADR worden goedgekeurd. Die ADR behandelt
minimaal:

- welke battle-input de server bewaart;
- wat client-side wordt gesimuleerd en hoe manipulatie wordt gedetecteerd;
- deterministische seeds, replay of andere verificatie;
- defense-team snapshots en contentversies;
- result signing/validation;
- disconnects, retries en dubbele submissions;
- MMR-formule, seizoenen en reset;
- antifraude, rate limits en auditdata.

Tot die ADR bestaat, mag de client geen officiële win/loss-, rank- of
MMR-mutatie indienen.

## 6. Authenticatie, autorisatie en keys

- De Unity-client gebruikt een Supabase publishable key en gebruikers-JWT.
- Leid het account-ID af uit de geverifieerde JWT; accepteer dit niet als
  beslissend requestveld.
- Een secret- of service-role key bestaat alleen als serversecret.
- Elevated databaseaccess wordt pas gemaakt of gebruikt na authenticatie en
  use-caseautorisatie.
- Spelerendpoints verifiëren standaard de JWT.
- Officiële Wave-3-Souls, Soulcaster-XP, Gems, summoning, currencies en rewards
  vereisen bovendien een permanent-accountcapability. Een guestidentiteit of
  lokaal guest-ID is nooit voldoende autoriteit.
- Een webhook valideert een providersignature, timestamp/replayvenster en
  eventueel IP-/ratebeleid voordat verwerking begint.
- Accountkoppeling, economy, purchases, rewards, summoning en Arena hebben
  actorgerichte rate limits en use-casequota's uit serverconfiguratie.
- Autoriseer per resource en per actie. “Aangemeld” betekent niet automatisch
  “eigenaar” of “mag muteren”.

Sla refresh tokens alleen op via een platformveilige
`ISecureSessionStore`. Easy Save 3 is geen veilige tokenstore.

## 7. PostgreSQL-ontwerp

### 7.1 Schema's en exposed data

Houd server-only state in een niet-exposed schema. Expose alleen wat de
Data API daadwerkelijk aan de client moet tonen.

- Exposed tabellen hebben RLS, grants en geteste policies.
- Exposed views gebruiken `security_invoker = true`.
- De client krijgt minimale read models, geen directe write-toegang tot
  waardevolle tabellen.
- Ledgers, purchases, idempotency, antifraude, summonrolls en
  Arena-verificatie blijven server-only.
- Statische contentdefinities staan los van spelerspecifieke ownership- en
  progressierijen. Iedere spelersrij heeft precies één aantoonbare eigenaar.
- Gepubliceerde Wave-3-catalogreleases koppelen SoulData, skills, GemData,
  Gem Sets, statcurves, summonpools, rewardtabellen en replayprotocolversies.
  Account-owned rows verwijzen naar zo'n stabiele release of definitie zonder
  de gerolde/ontwikkelde instancewaarden bij catalogupdates te overschrijven.
- Encountertickets, transcripts, replaystatus, first clears en pending reward
  deliveries hebben server-only mutatiepaden. Exposed read models tonen alleen
  de velden die de eigenaar voor status en herstel nodig heeft.

### 7.2 Integriteit

Gebruik PostgreSQL-constraints als laatste verdedigingslaag:

- primary keys voor iedere tabel;
- foreign keys voor relaties;
- `NOT NULL` voor vereiste waarden;
- `UNIQUE` voor correct gescopete operation- en providertransactie-ID's;
- `CHECK` voor bereiken en geldige statussen;
- expliciet deletion behavior;
- server-/databasetijd voor officiële timestamps.

Databasefuncties zijn standaard `SECURITY INVOKER`. Een noodzakelijke
`SECURITY DEFINER`-functie staat in een private schema, fixeert een lege
`search_path`, gebruikt volledig gekwalificeerde namen en heeft minimale
`EXECUTE`-rechten. Trek ook bij niet-publieke invokerfuncties het
standaardrecht voor `PUBLIC` in en grant alleen de benodigde rollen.

Documenteer per authoritative datacategorie de eigenaar, bron van waarheid,
relaties en goedgekeurde bewaartermijn. Accountverwijdering laat geen
verweesde ownershiprijen achter en volgt het vastgelegde
anonimiserings-/transactieretentiebeleid.

### 7.3 Queries

- Noem benodigde kolommen; gebruik nooit `SELECT *`.
- Filter en pageer vroeg met een stabiele unieke sortering.
- Vermijd N+1-requests en onbegrensde scans.
- Indexeer voor concrete joins, filters, ordering, constraints en
  RLS-policies.
- Controleer kritieke plannen met `EXPLAIN (ANALYZE, BUFFERS)` op
  representatieve niet-productiedata.
- Meet voor en na een optimalisatie.

## 8. API-contracten

Een contract bevat alleen benodigde velden. Gebruik:

- een expliciete contractversie bij langdurig offline of mobiel gebruik;
- stabiele machineleesbare foutcodes;
- UTC-timestamps vanuit de server;
- een serverrevision voor gesynchroniseerde accountstate;
- een operation-ID voor mutaties;
- een correlation-ID voor tracing.
- een serverconfiguratieversie voor versiegevoelige mutaties.
- een catalog-/rules-/rewardversie en integriteitshash voor een
  rewarddragend encounterticket.

`profile-v1` blijft backward-compatible. `profile-v2` voegt Soulcasterlevel,
XP, zes Gem Slot-koppelingen en de Wave-3-readmodels additief toe; oudere
clients krijgen geen impliciete writebevoegdheid op de nieuwe state.

Maak onderscheid tussen:

- **validation error:** request is ongeldig;
- **unauthenticated:** identiteit ontbreekt of is ongeldig;
- **forbidden:** identiteit heeft geen recht;
- **conflict:** basisstate/revision is niet meer geldig;
- **rejected:** geldige intentie voldoet niet aan use-caseregels;
- **temporarily unavailable:** uitkomst is nog niet definitief;
- **accepted/confirmed:** definitieve serveruitkomst.

Publiceer geen interne tabelnamen, SQL-fouten, stacktraces of providersecrets
in responses.

## 9. Versiebeheer en deployment

Gebruik gescheiden Supabase-projecten of aantoonbaar gescheiden omgevingen voor
development, staging en production.

Deploymentvolgorde:

1. Test migrations met een schone lokale reset.
2. Draai database- en Function-tests lokaal.
   Verifieer daarbij per Function de gepinde `deno.json`-dependencies en het
   gecommitteerde lockfile in frozen mode.
3. Deploy compatibele schema-uitbreiding naar staging.
4. Deploy en test de backend in staging.
5. Test ondersteunde en nieuwe clientcontracten.
6. Deploy migrations via één geserialiseerde productionjob.
7. Deploy Functions en voer smoke tests uit.
8. Observeer errors, latency, denied access en businessmetrics.
9. Voer een niet-gevoelige healthcheck uit op Auth, PostgreSQL en alle vereiste
   Functions in de doelomgeving.
10. Voer contract-cleanup pas later uit.

Voor mobiele breaking changes geldt expand–migrate–contract. Een reeds
gedeployde migration blijft immutabel.

## 10. Observability en privacy

Log gestructureerd en minimaal:

- function/use-case;
- correlation-ID en operation-ID;
- gehashte of niet-herleidbare actorreferentie waar mogelijk;
- resultaatcode en duur;
- retry/providerstatus zonder geheime payload;
- relevante serverrevision.

Log nooit:

- access- of refresh tokens;
- Authorization-headers;
- secret- of service-role keys;
- volledige aankoopreceipts;
- wachtwoorden;
- volledige profiel- of inventorypayloads.

Metrics voor kritieke flows omvatten latency, foutpercentage, conflicts,
idempotente retries, purchasevalidation failures, summon- en economyinvarianten
en Arena-afwijzingen. Alerts moeten actiegericht zijn en geen persoonsgegevens
bevatten.

Registreer verdachte of geweigerde waardevolle mutaties met niet-gevoelige
identifiers en redenclassificatie. Beveiligingslogging mag geen automatische
permanente straf opleggen zonder goedgekeurde antifrauderegel en reviewpad.

### 10.1 Accountbeheer en privacy

- Een gevoelige accountactie vereist herauthenticatie.
- Accountverwijdering heeft een bevestigde self-serviceflow.
- Persoonsgegevens worden verwijderd of geanonimiseerd volgens een vooraf
  goedgekeurd beleid; wettelijk vereiste transactierecords blijven afgeschermd.
- Leg per datacategorie retention, verwijderactie, verantwoordelijke en
  rechts-/productgrond vast zonder zelf termijnen te verzinnen.
- Een voltooide logout of accountverwijdering instrueert de client om tokens,
  accountspecifieke cache en zichtbare accountstate te wissen.
- Beheer- en supportmutaties zijn geautoriseerd, beperkt en auditbaar.

## 11. Monitoring, backups en disaster recovery

Vóór production zijn minimaal deze besluiten vastgelegd:

- `recoveryPointObjective`;
- `recoveryTimeObjective`;
- `backupRetention`;
- `restoreTestCadence`;
- incidentrollen en bevoegde restore-rollen.

De waarden volgen het gekozen Supabase-productieplan en worden door de
projecteigenaar goedgekeurd; dit document verzint geen getallen.

- Monitor database-/Functionlatency, errors, storage, connections, trage
  queries en kritieke purchase-, ledger-, sync- en Arena-invarianten.
- Bescherm backups volgens het bewaarbeleid en controleer of alle
  authoritative schema's en data worden gedekt.
- Test vóór release herstel naar een geïsoleerde niet-productieomgeving en
  verifieer schema, aantallen, ownership, ledgers, purchases en integriteit.
- Een productionrestore vereist bevoegde rollen, auditlogging en een
  vooraf beschreven communicatie- en verificatieplan.
- De incidentprocedure kan waardevolle writes tijdelijk blokkeren terwijl
  veilige reads of onderhoudsmeldingen beschikbaar blijven.
- Test point-in-time herstel rond een purchase- en Arena-mutatie zodra het
  gekozen plan dit ondersteunt.
- Backups vervangen geen migrations, idempotency of audittrail.

## 12. Teststrategie

| Testlaag | Verantwoordelijkheid |
| --- | --- |
| Pure unit tests | Policies, berekeningen, mapping en validatie |
| Function tests | HTTP-contract, auth, autorisatie en providerfouten |
| Database-tests | Constraints, RLS, grants, functies en concurrency |
| Integratietests | Function plus lokale/staging-Supabase |
| Contracttests | Ondersteunde Unity-clientversies tegen backendcontract |
| End-to-end smoke | Account, sync, summon, Wave-3 encounterreplay/reward, purchase en Arena-kernpad in staging |

Kritieke mutaties testen altijd de eerste request, identieke retry,
gelijktijdige duplicate en partial/provider failure. Tests gebruiken geen
productieaccount, productiekeys of echte betaaltransacties.

Wave-3-rewardtests voegen dezelfde ticket/transcriptvectoren aan client en
server toe, controleren alle protocolgrenzen, divergentie naar
`pending_review`, exactly-once grants en volledige rollback. Een gedeelde seed
of gedeeltelijk overeenkomende damage-uitkomst is geen paritybewijs.

## 13. Architectuurbesluiten die een ADR vereisen

Maak vooraf een ADR voor:

- Arena-resultaatverificatie en MMR;
- keuze of vervanging van de Unity Supabase-adapter;
- tijdelijke fallback naar een legacy `anon` key;
- een publiek endpoint of webhook zonder normale JWT-verificatie;
- een uitzonderlijke `SECURITY DEFINER`-constructie;
- overdraagbare waarde uit offline/guestprogressie;
- wijziging van het Wave-3 replayprotocol, de ticketautoriteit of de
  permanent-account-only grens;
- nieuwe serverprovider, betaalprovider of secretmanagementoplossing;
- wijziging van de authority- of conflictregels;
- een breaking contract- of datamigratie;
- RPO, RTO, backupretentie en restore-/incidentprocedure;
- accountverwijdering, privacyretentie en wettelijk bewaarde transactiedata;
- productieactivatie en governance van serverconfiguratie.

## 14. Bronnen

- [Supabase — Row Level Security](https://supabase.com/docs/guides/database/postgres/row-level-security)
- [Supabase — Securing your data](https://supabase.com/docs/guides/database/secure-data)
- [Supabase — API keys](https://supabase.com/docs/guides/getting-started/api-keys)
- [Supabase — Edge Functions](https://supabase.com/docs/guides/functions)
- [Supabase — Function dependencies](https://supabase.com/docs/guides/functions/dependencies)
- [Supabase — Database migrations](https://supabase.com/docs/guides/deployment/database-migrations)
- [Supabase — Managing environments](https://supabase.com/docs/guides/deployment/managing-environments)
- [Supabase — Database backups](https://supabase.com/docs/guides/platform/backups)
- [PostgreSQL — Row security](https://www.postgresql.org/docs/current/ddl-rowsecurity.html)
- [PostgreSQL — Constraints](https://www.postgresql.org/docs/current/ddl-constraints.html)
- [PostgreSQL — Using EXPLAIN](https://www.postgresql.org/docs/current/using-explain.html)
