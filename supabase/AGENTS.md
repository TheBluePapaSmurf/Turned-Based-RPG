# Supabase-regels

Deze instructies gelden voor de volledige map `supabase/`. Lees daarnaast de
root-`AGENTS.md` en het dichtstbijzijnde onderliggende `AGENTS.md`.

## Vaste architectuurbesluiten

- Supabase PostgreSQL is vanaf de eerste implementatie de enige online
  database.
- SQLite is verboden, ook voor prototypes, tests, lokale development en
  tijdelijke adapters. Het oude SQLite-project is geen broncode voor dit
  nieuwe project.
- Houd drie grenzen strikt gescheiden:
  - `Client/` bevat de Unity-client en geen SQL of serversecrets;
  - `supabase/functions/` bevat backend- en integratielogica;
  - `supabase/migrations/` bevat schema, constraints, grants, policies,
    databasefuncties en views.
- Functies mogen geen Unity-code importeren. Migrations bevatten geen
  presentatie- of clientlogica.
- Gebruik afzonderlijke local/development-, staging- en
  productionomgevingen. Experimenteer nooit in production.
- Lees vóór een wijziging
  `Docs/Architecture/BackendArchitecture.md`; lees bij opslag of synchronisatie
  ook `Docs/Architecture/SaveAndSync.md`.

## Vertrouwensgrens

De Unity-client is niet vertrouwd. De server bepaalt de officiële staat van:

- accounts, accountlevel, unlocks en gesynchroniseerde campaignprogressie;
- uiterlijk, element en skillloadout van de Soulcaster;
- premium currency, Soul Coins en andere economybalansen;
- Souls, Soul-progressie, Soul Fragments en beschermde inventory- en
  uitrustingsdata;
- aankopen, aankoopgeschiedenis en aankoopbeloningen;
- summoning en duplicate-conversie;
- daily rewards en servertimers;
- Arena-resultaten, rank en MMR.

Een waardevolle mutatie volgt altijd dit patroon:

1. De client stuurt een intentie met een idempotency key, nooit een nieuw
   eindtotaal.
2. De backend verifieert de identiteit en valideert rechten, huidige staat,
   kosten, limieten en invoer.
3. De server berekent het resultaat.
4. PostgreSQL schrijft alle samenhangende wijzigingen atomisch.
5. De database dwingt idempotency en invarianten af.
6. Alleen de bevestigde serverstate wordt officieel.

Vertrouw nooit een `user_id`, prijs, reward, currencytotaal, summonresultaat,
Arena-uitslag of device-tijd uit de requestbody.

Scope een idempotencyrecord minimaal op geverifieerde actor, use-case en
`operationId`. Bewaar een canonieke payloadhash en het definitieve resultaat.
Dezelfde ID met een andere payload wordt geweigerd. Leg vóór productie per
operationtype een bewaartermijn vast die de volledige retry- en
reconciliatieperiode dekt; verzin geen termijn tijdens implementatie.

## Authenticatie en secrets

- De Unity-client gebruikt uitsluitend een publishable key en de JWT van de
  aangemelde gebruiker.
- De legacy `anon` key vereist een ADR wanneer de gekozen Unity-adapter
  publishable keys aantoonbaar nog niet ondersteunt.
- Secret-, service-role- en databasekeys bestaan uitsluitend in beveiligde
  serveromgevingen. Ze mogen nooit in Git, Unity, Easy Save, logs, snapshots of
  clientconfiguratie terechtkomen.
- Authenticated spelerendpoints verifiëren de JWT. Leid de actor af uit de
  geverifieerde identiteit.
- Een publiek endpoint of webhook zonder normale JWT-verificatie vereist een
  afzonderlijke authenticatie- of signaturestrategie, rate limiting, tests en
  een ADR.
- Authenticated endpoints voor accountkoppeling, economy, purchases, rewards,
  summoning en Arena gebruiken eveneens server-side rate limits en
  use-casequota's. De concrete grenzen komen uit goedgekeurde
  serverconfiguratie.
- Log nooit tokens, Authorization-headers, receipts, persoonsgegevens of
  secrets. Gebruik redactie en minimale, gestructureerde metadata.

## API- en datacontracten

- Houd transport-DTO's, backendmodellen en databasemodellen gescheiden.
- Gebruik kleine, use-casegerichte contracten; maak geen algemene
  `BackendManager`, `DatabaseManager` of universeel CRUD-endpoint.
- Versieer contracten die door reeds uitgebrachte mobiele clients worden
  gebruikt.
- Gebruik stabiele foutcodes voor clientgedrag. Stuur geen stacktraces of
  database-details naar de client.
- Valideer alle externe invoer op type, formaat, bereik, lengte, enumwaarden en
  toegestane content-ID's.
- Retrybare mutaties gebruiken dezelfde idempotency key bij iedere retry.
- Voorkom N+1-roundtrips. Gebruik een gericht read model of een atomaire
  databaseoperatie wanneer één use-case anders meerdere afhankelijke calls
  vereist.

## Verplichte verificatie

Voor iedere wijziging:

- koppel de wijziging aan een GDD-feature en acceptatiecriterium;
- test met de lokale Supabase-stack en niet tegen production;
- test auth, autorisatie, ongeldige invoer en toegang als andere gebruiker;
- test idempotente retries en gelijktijdige verzoeken bij waardevolle
  mutaties;
- test constraints, grants en RLS wanneer data-access verandert;
- voer een schone database-reset uit wanneer migrations veranderen;
- controleer backwards compatibility met ondersteunde mobiele clientversies;
- controleer via een niet-gevoelige healthcheck of Auth, PostgreSQL en vereiste
  serverfuncties in de bedoelde omgeving bereikbaar zijn;
- rapporteer uitgevoerde tests en resterende beveiligings- of datarisico's.

Een taak is niet klaar wanneer alleen het succespad werkt.
