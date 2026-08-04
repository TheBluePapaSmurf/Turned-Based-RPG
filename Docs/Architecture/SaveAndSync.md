# Save- en synchronisatiearchitectuur — Soul Casters

## 1. Kernregel

**Easy Save 3 bewaart voor gemak; Supabase bewaart de waarheid.**

De campaign kan offline worden gespeeld, maar lokale data mag geen officiële
economy-, aankoop-, summoning-, Wave-3-collection/reward- of Arena-state
creëren. Gameplay en UI benaderen
opslag via Application-ports en de services `SaveAuthority` en
`ProgressSyncService`; zij roepen Easy Save of Supabase niet rechtstreeks aan.

SQLite speelt geen rol in deze architectuur.

## 2. Begrippen

| Begrip | Betekenis |
| --- | --- |
| Authoritative state | Door de officiële bron bevestigde staat |
| Cache | Lokale kopie die sneller zichtbaar is, maar kan verouderen |
| Device settings | Lokale instellingen die alleen voor dit apparaat gelden |
| Pending operation | Nog niet definitief door de server beoordeelde intentie |
| Server revision | Monotone versie van bevestigde accountstate |
| Operation ID | Unieke sleutel waarmee een mutatie veilig kan worden herhaald |
| Guest profile | Uitsluitend lokaal profiel zonder duurzame cloudidentiteit |

## 3. Data-eigenaarschap

### 3.1 Supabase is authoritative

- permanent account, identiteit, accountlevel en unlocks;
- gesynchroniseerde campaignprogressie;
- uiterlijk, element, skillloadout, level 1 t/m 40, XP en zes Gem Slots van de
  Soulcaster;
- premium currency, Soul Coins en economybalansen;
- Souls, Soul-progressie, Soul Fragments en beschermde inventory- en
  uitrustingsdata;
- aankopen en aankoopgeschiedenis;
- daily rewards, cooldowns en timers;
- summoning, duplicate-conversie, encountertickets, replaybevestiging en
  campaignrewards;
- Arena-resultaten, rank en MMR.

### 3.2 Easy Save 3 is authoritative

- audio-instellingen;
- video-/graphicsinstellingen;
- control- en sensitivity-instellingen;
- accessibilityinstellingen;
- andere expliciet devicegebonden voorkeuren.

### 3.3 Easy Save 3 mag cachen

- profielweergave;
- laatst bevestigde Souls en inventory;
- laatst bevestigde Soulcasterprogressie, Gems en Wave-3-readmodels;
- laatst bevestigde campaign- en accountstate;
- serverrevision en cachetijd;
- afzonderlijke pending offline operations.
- ongebruikte server-issued encountertickets en bijbehorende pending
  beslis-/QTE-transcripts, geïsoleerd per account en contentrelease.

Easy Save-encryptie is geen security boundary. Een aangepaste lokale save wordt
altijd behandeld als onbetrouwbare input.

## 4. Clientcomponenten

### 4.1 `SaveAuthority`

`SaveAuthority` biedt één consistente read view aan gameplay:

- combineert device settings, confirmed serverstate en toegestane tijdelijke
  offlineweergave;
- markeert data als `confirmed`, `cached`, `pending` of `unavailable`;
- beslist nooit zelf dat lokale economy- of PvP-data officieel is;
- publiceert wijzigingen zonder UI of features rechtstreeks met opslagproviders
  te koppelen.

### 4.2 `ProgressSyncService`

`ProgressSyncService`:

- herstelt een sessie via veilige platformopslag;
- haalt authoritative snapshots op;
- verwerkt de pending queue;
- past conflictregels toe;
- vernieuwt de lokale cache;
- beheert begrensde retries, connectivitystatus en syncstatus.

Het is een orchestrator, geen plaats voor combat-, economy- of
progressionregels.

### 4.3 Provideradapters

- `EasySaveCacheStore` implementeert een cacheport en is de enige laag die Easy
  Save 3 direct aanroept.
- `SecureSessionStore` implementeert platformveilige sessieopslag. Het is geen
  Easy Save-spelbestand.
- Gerichte Supabase-repositories/gateways implementeren Application-ports per
  bounded context.
- Transport- en cache-DTO's worden bij de adaptergrens gemapt naar eigen
  modellen.

## 5. Cacheformaat

Isoleer iedere accountcache en pending queue. Een cache-envelop bevat minimaal:

```text
schemaVersion
environmentId
accountId
serverRevision
cachedAtUtc
payload
checksumOrIntegrityMetadata
```

`environmentId` identificeert de bedoelde buildomgeving en het
Supabase-project zonder een secret te bevatten.

`profile-v1` blijft leesbaar voor bestaande clients. `profile-v2` voegt
Soulcasterlevel, XP, zes Gem Slot-koppelingen en Wave-3-readmodels additief toe.
Een v1-cache kan de nieuwe velden niet officieel initialiseren of overschrijven;
na sessieherstel levert de server de volledige v2-snapshot.

Aanvullende regels:

- cache, pending queue en sessieopslag zijn geïsoleerd per environment én
  account/guestprofiel;
- een accountcache wordt nooit onder een ander account of Supabase-project
  geladen;
- device settings staan los van accountcache;
- pending operations staan los van het confirmed snapshot;
- cachemigraties zijn expliciet en versieerbaar;
- een onbekende nieuwere schemaversie wordt niet destructief overschreven;
- een corrupte cache mag worden genegeerd of verwijderd zonder serverdata te
  verliezen;
- schrijf atomisch of via temp-plus-replace zodat een crash geen half bestand
  oplevert;
- bewaar alleen data die voor offline UX of snelle startup nodig is.

## 6. Startup voor een permanent account

Gebruik deze volgorde:

1. Laad device settings.
2. Laad het laatst bevestigde cachesnapshot voor snelle startup.
3. Toon cached data expliciet als mogelijk verouderd.
4. Herstel de sessie via `SecureSessionStore`.
5. Haal de authoritative Supabase-state en serverrevision op.
6. Vergelijk account-ID en cacheversie voordat iets wordt samengevoegd.
7. Dien toegestane pending operations één voor één of in begrensde batches in.
8. Laat de server iedere operation idempotent accepteren, afwijzen of als
   conflict markeren.
9. Haal de definitieve serverstate op.
10. Vervang het confirmed lokale snapshot en publiceer de nieuwe state.
11. Verwijder alleen operations met een definitieve serveruitkomst.

Een cache mag de UI sneller vullen, maar Supabase overschrijft officiële
account-, economy- en PvP-waarden zodra de serverstate is ontvangen.

### 6.1 Sync-triggers en serialisatie

Start synchronisatie bij initial login/session restore, handmatige retry,
reconnect en app-resume wanneer dat veilig is.

- Per environment en profiel mag maximaal één syncpipeline muterende requests
  uitvoeren.
- Iedere verzonden batch heeft een unieke `batchId` en bevat een geordend,
  begrensd bereik aan operations.
- Een tweede handmatige sync sluit niet parallel aan, maar gebruikt de actieve
  status of wordt gecontroleerd erna gepland.
- Publiceer voortgang, laatste succesvolle sync en pending count via
  `ProgressSyncService`.

## 7. Gedrag bij netwerkproblemen

Wanneer session restore of ophalen mislukt:

- verwijder cache of pending operations niet;
- houd het laatst bevestigde snapshot beschikbaar;
- laat de toegestane campaign offline doorgaan;
- schakel shop, purchases, online summoning en Arena uit;
- toon een duidelijke offline- en syncstatus;
- gebruik exponential backoff met jitter en een maximum;
- retry nooit iedere frame;
- behandel timeout of verbindingsverlies als `unknown`, niet als definitieve
  afwijzing.

Wanneer een mutatieresponse verloren gaat, wordt dezelfde operation-ID
hergebruikt. Maak nooit automatisch een nieuwe intentie voor dezelfde aankoop,
summon of reward.

## 8. Pending offline operations

Upload nooit een volledig Easy Save-bestand als officiële voortgang. Een
pending operation is een klein semantisch command met minimaal:

```text
operationId
operationType
contractVersion
accountId
baseServerRevision
clientSequence
dependsOnOperationIds
createdAtLocal
payload
retryMetadata
```

`createdAtLocal` is alleen diagnostisch en bepaalt geen reward, cooldown of
volgorde die officiële waarde oplevert. `accountId` dient lokaal voor
partitiescheiding; de server leidt de actor altijd af uit de JWT.
`clientSequence` is een per queue monotone volgorde en wordt samen met
operationdependencies gebruikt om causale campaignevents geordend aan te
bieden.

Een versieerbare `SyncPolicy` bevat minimaal `maxPendingOperations`,
`maxPendingAge` en `maxBatchOperations`. De projecteigenaar stelt de waarden
vast; Codex verzint geen limieten. Waarschuw voordat onbevestigde voortgang
door een goedgekeurde limiet risico loopt en verwijder haar nooit
stilzwijgend.

### 8.1 Alleen expliciet toegestane operations

Een operation mag offline worden bijgehouden wanneer:

- het operationtype op een expliciete allowlist staat;
- de payload klein, versieerbaar en valideerbaar is;
- de server een anti-duplicatie- en conflictstrategie heeft;
- de operation geen betaalde of competitieve waarde kan creëren zonder
  afzonderlijke servervalidatie.

Zonder goedgekeurd servermodel verwerkt offline sync alleen niet-economische
campaignstate of expliciet begrensde niet-premium voortgang.

Een Wave-3-encountertranscript is de enige toegestane rewardgerelateerde
offline operation en bestaat uitsluitend voor een vooraf server-issued ticket
van een permanent account. Het transcript bevat geen Victory, rewardtotalen,
AI-keuzes of RNG-uitkomsten; alleen de geordende spelerbeslissingen en
QTE-timing/input worden aangeboden.

### 8.2 Wave-3 encountertickets en replay

- Het immutable ticket bevriest encounter, team, relevante revisions, seed,
  rules-, catalog- en rewardversies plus integriteitshash.
- Per encounter/team/contentrelease mogen maximaal drie ongebruikte offline
  tickets bestaan; ieder ticket verloopt na zeven dagen.
- De lokale queue begrenst een submission op 512 beslissingen, 512 QTE-events
  en 256 KiB. De server handhaaft daarnaast 128 rondes en 1024 globale acties.
- De server replayt AI, RNG, outcome en rewards volledig. Divergentie of een
  grensoverschrijding wordt `pending_review`; er wordt geen reward gegrant.
- Ticketconsumptie en rewardtoekenning zijn single-use, atomisch en
  idempotent. Verlies van de response bewaart dezelfde operation-ID en payload.
- Een campaignticket is nooit geldig voor Arena.

### 8.3 Offline verboden

- premium currency uitgeven;
- real-money purchases starten of beloningen toekennen;
- betaald of online summonen;
- beschermde inventory/uitrusting of Soul ownership definitief wijzigen;
- daily rewards definitief claimen;
- Arena spelen of resultaten registreren;
- rank of MMR aanpassen;
- de deviceklok als officiële timer gebruiken.

## 9. Serveruitkomsten en conflicten

De server retourneert per operation een definitieve of tijdelijke status:

| Status | Betekenis | Clientactie |
| --- | --- | --- |
| `accepted` | Operation is definitief verwerkt | Snapshot vernieuwen en operation verwijderen |
| `rejected` | Geldige intentie voldoet niet aan regels | Reden tonen, snapshot vernieuwen en verwijderen |
| `conflict` | Basisstate is verouderd of incompatibel | Snapshot vernieuwen; alleen volgens expliciete regel opnieuw aanbieden |
| `pending` | Externe/serveruitkomst nog niet definitief | Operation bewaren en later met dezelfde ID retryen |
| `unknown` | Geen betrouwbare response ontvangen | Operation bewaren; dezelfde ID retryen |

Conflictregels:

- Supabase wint voor account, progression, economy, purchases, Souls,
  inventory, rewards en Arena.
- Easy Save wint alleen voor device settings.
- Economy-, unlock- en rewardconflicten worden nooit stilzwijgend gemerged.
- “Nieuwste timestamp wint” is verboden voor officiële state.
- Een serverrefresh verwijdert niet de gehele pending queue.
- Alleen de operation met een definitieve uitkomst wordt verwijderd.
- Een afgewezen event krijgt een begrijpelijke reden of quarantainepad en
  blokkeert niet automatisch latere onafhankelijke geldige events.

## 10. Idempotency en concurrency

- De client genereert één operation-ID per gebruikersintentie.
- Iedere retry gebruikt exact dezelfde ID en payload.
- PostgreSQL bindt actor, use-case en operation-ID aan een canonieke
  payloadhash en dwingt uniciteit af.
- Dezelfde ID met een andere payload wordt geweigerd.
- De server bewaart of reconstrueert hetzelfde definitieve resultaat.
- Een nieuwe operation-ID betekent een nieuwe intentie en wordt nooit door de
  retrylaag verzonnen.
- Balances en limieten worden gecontroleerd in dezelfde atomaire operatie als
  de write.
- Test dubbele taps, app-kill tijdens een request, reconnect, gelijktijdige
  devices en out-of-order responses.

## 11. Gastprofielen

Een gastprofiel:

- bestaat uitsluitend lokaal;
- heeft geen duurzame Supabase-identiteit of cloudsave;
- kan de toegestane offline campaign spelen;
- mag bij een verbinding de online shopcatalogus bekijken;
- gebruikt geen Arena, real-money purchases, premium spend of online
  summoning;
- kan geen officiële Wave-3-Soul Collection, Soul-/Soulcaster-XP, fragments,
  Soul Coins, Soul Stones, Gems, upgrades of rewards maken of muteren;
- kan later aan één permanent account worden gekoppeld.

### 11.1 Eenmalige accountkoppeling

Accountkoppeling is één servergevalideerde, idempotente import:

1. Maak of verifieer het permanente account.
2. Bouw een expliciete guest-migration DTO; upload nooit het Easy Save-bestand.
3. Valideer schemaVersion, content-ID's, bereiken, volgorde en maxima.
4. Importeer alleen gewhiteliste campaign- en niet-premiumvelden. Wave-3-
   Souls, Soulcaster-XP, fragments, currencies, Gems, summoning en rewards zijn
   niet overdraagbaar.
5. Importeer geen premium currency, purchases, Arena-data, betaalde items of
   lokaal geclaimde betaalde rewards.
6. Wanneer het doelaccount al betekenisvolle progressie bevat, overschrijf of
   merge niets automatisch. Blokkeer de import totdat de goedgekeurde
   gebruikerskeuze of het supportpad is toegepast.
7. Dwing per guestsave-/doelaccountcombinatie af dat dezelfde migratie maximaal
   één keer wordt voltooid.
8. Bewaar operation-ID en definitieve uitkomst voor veilige retries.
9. Haal na succes het authoritative accountsnapshot op.
10. Verwijder het lokale guestprofiel pas nadat de accountsnapshot veilig
    lokaal is opgeslagen; vervang het door de accountcache.

ADR-0009 bevestigt dat officiële Wave-3-waarde permanent-account-only blijft.
Wanneer guestprogressie later toch overdraagbare economische waarde krijgt, is
vooraf een nieuw ADR nodig voor anti-tamper, maxima en anti-duplicatie.

## 12. Accountwisseling en uitloggen

- Stop actieve sync voordat de actieve accountcontext wijzigt.
- Waarschuw bij pending offline progressie en bied eerst veilige sync/retry aan.
- Start geen accountwissel terwijl een platformaankoop actief wordt afgerond.
  Een al server-side pending aankoop blijft aan de oorspronkelijke actor en
  providertransactie gebonden en wordt nooit aan de volgende account
  toegewezen.
- Annuleer of laat lopende requests gecontroleerd eindigen.
- Label iedere response met de accountcontext waarvoor zij is gestart; pas een
  late response nooit toe op het nieuwe account.
- Flush alleen veilige device settings.
- Na bevestigde logout: wis tokens via `SecureSessionStore` én verwijder de
  accountspecifieke cache, pending queue en actieve runtime-state. Officiële
  Supabase-data blijft behouden.
- Laad daarna pas de andere accountcache.
- Toon nooit tijdelijk Souls, inventory of profieldata van de vorige speler.

Device settings mogen na logout behouden blijven omdat zij niet
accountspecifiek zijn.

## 13. Cachemigratie en herstel

Iedere cacheversiewijziging heeft:

- een bron- en doelversie;
- een pure, testbare migratiestap;
- validatie na migratie;
- een herstelbare kopie vóór iedere risicovolle lokale migratie;
- veilig gedrag bij onbekende of corrupte data;
- een maximum voor bestand- en collectiongrootte.

Behoud de oorspronkelijke cache totdat de gemigreerde vorm is gevalideerd.
Voer migraties sequentieel uit; sla geen tussenversies stilzwijgend over. Als
een accountcache niet kan worden gemigreerd, haal dan opnieuw op uit Supabase.
Als een guestsave niet kan worden gemigreerd, verwijder hem niet automatisch:
toon herstelopties en behoud het originele bestand voor een gecontroleerde
reparatie.

## 14. Security en privacy

- Bewaar geen secret- of service-role keys in de client.
- Bewaar sessietokens niet als normale Easy Save-data.
- Gebruik platformveilige opslag voor refresh tokens; houd access tokens waar
  praktisch in geheugen.
- Log geen savepayloads, tokens, receipts of persoonsgegevens.
- Een checksum detecteert corruptie maar bewijst niet dat lokale data eerlijk
  is.
- Minimaliseer cached persoonsgegevens en pas het bewaarbeleid toe bij logout,
  accountverwijdering en devicewisseling.

## 15. UX-statussen

De UI moet onderscheid kunnen tonen tussen:

- online en gesynchroniseerd;
- online en bezig met synchroniseren;
- offline met bruikbare cache;
- pending lokale campaignvoortgang;
- conflict dat gebruikersactie vereist;
- sessie verlopen;
- tijdelijk serverprobleem;
- feature niet beschikbaar zonder permanent account of verbinding.

Toon in het account- of pauzemenu de laatste succesvolle sync en een
begrijpelijke pending count. Onderscheid minimaal geen internet, sessie
verlopen, serveronderhoud en serverafwijzing. Meld pas `gesynchroniseerd` nadat
de relevante batch door de server is bevestigd.

Toon gecachte premium balance nooit alsof deze gegarandeerd actueel is.
Blokkeer een waardevolle handeling zolang de actuele serverstate niet kan
worden bevestigd.

## 16. Testmatrix

Test minimaal:

- eerste start zonder cache;
- snelle start met geldige cache;
- corrupte, te oude en onbekend nieuwe cacheversie;
- geen netwerk vóór, tijdens en na login;
- app-kill vóór request, tijdens serverwrite en vóór responsverwerking;
- verloren response gevolgd door idempotente retry;
- stale serverrevision en expliciet conflict;
- geordende queue, batchretry, queueleeftijd/-omvang en één actieve sync;
- twee devices die dezelfde balance muteren;
- development/staging/productioncache met dezelfde account-ID;
- accountwisseling met late responses;
- logout met pending progressie en pending/in-flight purchase;
- gueststart, guestprogressie en eenmalige accountkoppeling;
- guestimport naar een account met bestaande progressie;
- gemanipuleerde guest DTO en te hoge waarden;
- guest-Souls, Soulcaster-XP, Gems, currencies en rewards expliciet geweigerd
  bij runtimegebruik en guestlink;
- maximaal drie offline encountertickets per encounter/team/contentrelease,
  expiry na zeven dagen en harde account-/environmentisolatie;
- transcriptretry met identieke operation-ID, gewijzigde payload, late
  response, replaydivergentie en `pending_review` zonder grant;
- 128/1024/512/512/256-KiB replaygrenzen en een campaignticket dat voor Arena
  wordt aangeboden;
- offline shop/Arena en guest purchase/premium/Arena geblokkeerd, terwijl de
  online guestcatalogus leesbaar blijft;
- device settings die lokaal blijven zonder serverstate te overschrijven.

Tests bewijzen zowel dat geldige voortgang behouden blijft als dat lokale
manipulatie geen officiële waarde kan creëren.
