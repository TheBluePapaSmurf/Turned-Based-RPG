# Edge Function-regels

Deze regels gelden voor `supabase/functions/`, aanvullend op
`supabase/AGENTS.md` en de rootregels. De volledige architectuur staat in
`Docs/Architecture/BackendArchitecture.md`.

## Verantwoordelijkheid en structuur

- Een Edge Function bedient één duidelijke use-case of klein samenhangend
  endpointgebied.
- Houd de entrypoint dun: transport lezen, authenticeren, valideren, de
  use-case aanroepen en een response mappen.
- Plaats businessregels in kleine services of pure functies, niet in de
  HTTP-entrypoint.
- Plaats gedeelde code alleen in `_shared/` wanneer minimaal twee functies
  exact hetzelfde stabiele concept gebruiken. `_shared/` is geen dumpmap.
- Iedere gedeployde Function beheert haar Deno-configuratie in een eigen
  `deno.json`. Pin directe dependencies, commit het lockfile dat de gekozen
  tooling gebruikt en laat CI falen wanneer een frozen install/typecheck de
  vastgelegde dependencyset niet kan reproduceren.
- Geef bestanden en functies korte, concrete namen die hun ene
  verantwoordelijkheid beschrijven.
- Vermijd globale mutable state, service locators, god-functions en generieke
  repositorylagen die alle tabellen kunnen muteren.
- Importeer geen code uit `Client/` of `migrations/`. Gebruik expliciete
  contracten en gegenereerde of gecontroleerde types waar passend.

## Requestafhandeling

Iedere spelerrequest doorloopt in deze volgorde:

1. Accepteer alleen de bedoelde HTTP-methode en content type.
2. Verifieer de JWT en leid de actor daaruit af.
3. Parse en valideer de request met een expliciet schema.
4. Controleer use-caseautorisatie, limieten en huidige serverstate.
5. Voer de use-case uit.
6. Map het resultaat naar een klein, stabiel responsecontract.
7. Log alleen niet-gevoelige correlation-, operation- en resultaatmetadata.

- Neem nooit de gebruiker over uit een body- of queryparameter.
- Gebruik allowlists voor velden; negeer onbekende waardevolle velden niet
  stilzwijgend.
- Stel limieten in op bodygrootte, batchgrootte en paginagrootte.
- Pas voor abusegevoelige authenticated use-cases rate limits en quota's toe op
  de geverifieerde actor en waar passend aanvullende niet-gevoelige
  requestkenmerken. Hardcode geen productlimieten in het endpoint.
- Geef consistente HTTP-statussen en machineleesbare foutcodes terug.
- Interne fouten worden server-side geregistreerd, maar niet als stacktrace
  teruggestuurd.

## Server-authoritative mutaties

- Economy, purchases, summoning, rewards en Arena worden server-side
  gevalideerd en berekend.
- Laat de client een command indienen, bijvoorbeeld een product-ID of
  summonbanner-ID, nooit het gewenste saldo of resultaat.
- Voer samenhangende writes uit via één atomaire PostgreSQL-operatie. Losse
  databasecalls vanuit een Function zijn geen transactie.
- Iedere retrybare mutatie heeft een door de client gegenereerde
  `operationId`. Bind deze in PostgreSQL aan actor, use-case en canonieke
  payloadhash. Een identieke retry retourneert hetzelfde resultaat; dezelfde ID
  met een andere payload wordt geweigerd.
- Gebruik providertransactie-ID's als unieke sleutel bij aankoopvalidatie.
  Verifieer provider, omgeving, app/bundle-ID, product-ID, aankoopstatus en
  accountbinding waar beschikbaar. Ken pas daarna de server-side bekende
  productinhoud toe.
- Modelleer aankoopstatussen zoals pending, voltooid, geannuleerd,
  terugbetaald en ingetrokken expliciet; behandel een tijdelijke providerfout
  nooit als definitieve afwijzing.
- Summoning-randomness, kansen, pityregels en duplicate-conversie zijn
  server-side en auditbaar. De client levert nooit de uitkomst aan.
- Accepteer geen directe Arena-win, rank- of MMR-mutatie. Implementeer Arena pas
  volgens de goedgekeurde verificatiestrategie in een ADR.
- Gebruik server- of databasetijd voor rewards en cooldowns.

## Databasetoegang

- Selecteer alleen benodigde kolommen; `SELECT *` is verboden.
- Gebruik doelgerichte queries, RPC's of databasefuncties met begrensde
  resultaten.
- Een service-role/secret client mag pas worden gebruikt nadat authenticatie
  én use-caseautorisatie zijn geslaagd.
- Elevated toegang omzeilt geen businessvalidatie.
- Houd server-only tabellen en functies buiten exposed schemas.
- De Function mag niet vertrouwen op RLS als enige autorisatie; RLS blijft
  defense-in-depth.
- Gebruik geen dynamische SQL uit gebruikersinvoer.

## Betrouwbaarheid

- Externe calls hebben een timeout, begrensde retries en duidelijke
  foutafhandeling.
- Retry alleen tijdelijke fouten en voorkom retry storms.
- Maak side effects idempotent vóórdat retries worden toegevoegd.
- Bewaar operation- en idempotencyrecords volgens een goedgekeurde,
  configureerbare bewaartermijn die de volledige retry- en
  reconciliatieperiode dekt.
- Gebruik correlation IDs voor één verzoek en operation IDs voor één
  mutatie-intentie.
- Maak partial failure expliciet. Retourneer geen succes wanneer slechts een
  deel van een waardevolle mutatie is bevestigd.
- Log geen volledig request- of responseobject als dit tokens, receipts,
  persoonsgegevens of economygegevens kan bevatten.

## Tests en Definition of Done

Test minimaal:

- geen, verlopen, ongeldige en geldige authenticatie;
- onvoldoende rechten en cross-account toegang;
- ontbrekende, extra, verkeerd getypeerde en buiten-bereik invoer;
- eerste uitvoering, identieke retry en gelijktijdige dubbele request;
- onvoldoende saldo, limiet bereikt en conflicterende serverstate;
- database- en providerfouten zonder dubbele side effects;
- stabiele response- en foutcontracten.

Gebruik testaccounts en lokale/stagingproviders. Productiekeys, echte receipts
en productiegegevens zijn verboden in tests. Een Function is pas klaar nadat
lint, typecheck, functietests en geraakte database-tests slagen.
