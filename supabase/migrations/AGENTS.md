# PostgreSQL-migrationregels

Deze regels gelden voor `supabase/migrations/`, aanvullend op
`supabase/AGENTS.md` en de rootregels. Raadpleeg ook
`Docs/Architecture/BackendArchitecture.md` en `Docs/Standards/Performance.md`.

## Enige bron van schemawaarheid

- Iedere schema-, constraint-, index-, grant-, policy-, view- en
  databasefunctiewijziging staat in een migration.
- Wijzig staging of production niet handmatig via Table Editor of SQL Editor.
- Een gedeployde migration wordt nooit aangepast, hernoemd, verwijderd of
  herschikt. Voeg een nieuwe forward migration toe.
- Stop deployments bij schema drift; reconcile en review de werkelijke
  wijziging voordat verder wordt gegaan.
- Eén migration bevat één duidelijke schema-intentie en heeft een
  timestampnaam met concrete omschrijving.
- SQLite, `.db`-bestanden en dual-provider-schema's zijn verboden.

## Schema en integriteit

- Gebruik expliciet schema-qualified namen.
- Scheid statische, versieerbare contentdefinities van spelerspecifiek bezit en
  progressie. Iedere spelersgebonden rij heeft aantoonbaar precies één
  accounteigenaar.
- Iedere tabel heeft een primary key en passende `NOT NULL`-, `UNIQUE`,
  `CHECK`- en foreign-keyconstraints.
- Dwing invarianten in de database af; vertrouw niet alleen op client- of
  Function-validatie.
- Currency, fragments en aantallen gebruiken integers met grenzen, nooit
  floating point.
- Tijdstippen gebruiken `timestamptz` en server-/databasetijd.
- Economywijzigingen zijn atomisch en auditbaar; gebruik waar passend een
  append-only ledger.
- Idempotencyrecords binden actor, use-case, operation-ID, canonieke payloadhash
  en definitieve uitkomst. Een passende unieke constraint voorkomt zowel
  dubbele toepassing als hergebruik met een andere intentie.
- Providertransactie-ID's zijn binnen hun volledige provider-/appscope uniek.
- Bewaartermijnen voor idempotency, audit, aankopen en persoonsgegevens zijn
  expliciete projectconfiguratie of databeleid; verzin geen termijn in een
  migration.
- Kies deletion behavior van foreign keys expliciet. Gebruik geen brede
  cascade zonder beoordeeld datamodel.
- Accountdeactivatie of -verwijdering laat geen verweesde ownershipdata achter
  en respecteert het goedgekeurde anonimiserings- en transactieretentiebeleid.
- Voeg alleen indexes toe voor een concreet constraint-, join-, filter-,
  sorteer- of RLS-patroon.
- Documenteer bij nieuw of gewijzigd authoritative schema de data-eigenaar,
  bron van waarheid, relaties en bewaarbeleid.

## RLS, grants en exposed data

- Schakel RLS expliciet in voor iedere tabel in een exposed schema.
- Een exposed tabel krijgt in dezelfde migration de vereiste grants,
  policies en tests.
- Policies noemen expliciet de rol en gebruiken passende `USING` en
  `WITH CHECK`-voorwaarden.
- Test als niet-aangemelde gebruiker, eigenaar, andere gebruiker en met een
  gemanipuleerde owner-ID.
- Exposed views gebruiken `security_invoker = true`; anders blijven ze buiten
  exposed schemas of wordt toegang voor `anon` en `authenticated` ingetrokken.
- Economy-ledgers, purchases, idempotency, antifraude, summonresultaten en
  Arena-verificatiegegevens blijven server-only.
- `anon` en `authenticated` krijgen geen directe write-rechten op balances,
  aankopen, Soul ownership, beschermde inventory/uitrusting, summoning, rewards of
  Arena-rank/MMR.
- Bied de client alleen minimale read models of projections.
- RLS is defense-in-depth en vervangt geen server-side use-casevalidatie.

## Databasefuncties

- Gebruik standaard `SECURITY INVOKER`.
- Trek voor iedere niet-bewust publieke functie het standaardrecht
  `EXECUTE` in voor `PUBLIC` en verleen alleen expliciet benodigde rollen
  toegang. Dit geldt ook voor `SECURITY INVOKER`.
- Een `SECURITY DEFINER`-functie vereist een gedocumenteerde noodzaak en:
  - staat in een niet-exposed schema;
  - gebruikt `SET search_path = ''`;
  - gebruikt uitsluitend volledig schema-qualified objectnamen;
  - trekt `EXECUTE` in voor `PUBLIC`, `anon` en `authenticated`;
  - verleent alleen de benodigde serverrol toegang;
  - is geen algemene client-RPC.
- Dynamische SQL met onbetrouwbare invoer is verboden.
- Een waardevolle operatie valideert actuele staat en schrijft alles in één
  transactie.

## Queryperformance

- `SELECT *` is verboden in productiequeries, views en functies.
- Selecteer alleen benodigde kolommen.
- Filter vroeg, pageer begrensd en gebruik een stabiele, unieke sortering.
- Voorkom N+1-patronen en onbegrensde scans.
- Beoordeel kritieke queries en RLS-policies met
  `EXPLAIN (ANALYZE, BUFFERS)` in een veilige omgeving met representatieve
  data.
- Meet vóór en na optimalisatie; voeg geen speculatieve index toe.
- Houd rekening met write-amplification en opslagkosten van iedere index.

## Backwards compatibility

Uitgebrachte mobiele clients kunnen achterlopen. Gebruik voor breaking
wijzigingen **expand–migrate–contract**:

1. Voeg de nieuwe compatibele vorm toe.
2. Backfill data begrensd en controleer aantallen.
3. Ondersteun tijdelijk oude en nieuwe contracten.
4. Release en observeer de nieuwe client/servercode.
5. Verwijder de oude vorm pas later in een aparte migration, na de afgesproken
   compatibiliteits- en rollbackperiode.

Verwijder, hernoem of vernauw geen gebruikte kolom in dezelfde release als de
clientwijziging.

## Productieveiligheid

- Valideer iedere migration met een schone lokale `supabase db reset` en
  database-tests.
- Doorloop local/development, staging en pas daarna production.
- Controleer vóór risicovolle DDL het lockniveau, datavolume, uitvoertijd en
  rollback-/forward-fixplan.
- Stel passende `lock_timeout` en `statement_timeout` in.
- Gebruik voor een grote actieve tabel waar nodig
  `CREATE INDEX CONCURRENTLY`; voer dit alleen uit via een releasepad dat de
  statement niet in een transaction block zet.
- Een destructieve migration vereist expliciete toestemming, een gecontroleerd
  backup/PITR-mechanisme en een getest herstelplan.
- Serialiseer deployments: nooit twee gelijktijdige `supabase db push`-jobs.
- Controleer vóór production de migration history.
- Repareer een mislukte productionwijziging bij voorkeur met een gereviewde
  forward fix, niet met geïmproviseerde handmatige SQL.
- Seeds zijn herhaalbaar, niet-gevoelig en uitsluitend voor development/test.

## Vereiste tests

Een databasewijziging test minimaal:

- constraints en referentiële integriteit;
- toegestane en geweigerde RLS-paden;
- grants op tabellen, views, sequences en functies;
- eerste uitvoering en retry van idempotente mutaties;
- concurrency bij economy, purchases, summoning, rewards of Arena;
- queryplan en responstijd voor een gewijzigde kritieke query;
- compatibility met ondersteunde API- en mobiele clientversies.
