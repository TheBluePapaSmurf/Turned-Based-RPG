# ADR-0004 — Supabase, Auth en secure session storage

- Status: Accepted
- Datum: 2026-07-31
- Bijgewerkt: 2026-08-01
- GDD: ONL-001 t/m ONL-004, ACC-002, ACC-003
- Criteria: foundationrelevante criteria van ONL-001 t/m 004 en ACC-002/003

## Context

Permanente accounts en officiële online state moeten vanaf de eerste
implementatie Supabase/PostgreSQL gebruiken. De client is onbetrouwbaar en
community-SDK-compatibiliteit met Unity IL2CPP is niet vooraf bewezen.

## Besluit

- Local/development, staging en production hebben afzonderlijke environment
  identifiers, URLs en keys. Caches zijn per environment geïsoleerd.
- Unity commit geen omgevingkeys. Build-/runtimeconfiguratie ontvangt uitsluitend
  een Supabase publishable key; service-role-, secret- en databasekeys bestaan
  alleen in de serveromgeving.
- De gecommitte Bootstrap-scene blijft volledig leeg. Een Editor-only resolver
  leest procesvariabelen of de genegeerde root `.env.local`. Handmatige Editor
  Play Mode ontvangt de waarden alleen als tijdelijke processtate; batchtests
  gebruiken deze lokale configuratie niet.
- Iedere Player-build valideert URL, environment en moderne
  `sb_publishable_`-key vóór de build en injecteert ze uitsluitend in de
  in-memory build-scènekopie. Ontbrekende, gedeeltelijke, conflicterende of
  onveilige configuratie breekt de build in plaats van stilzwijgend een
  guest-only Player te produceren.
- De client gebruikt project-owned `IAuthGateway`, `IBackendHealthGateway` en
  profiel/syncgateways. De standaardimplementatie is de in ADR-0002 beschreven
  dunne HTTP-adapter totdat de SDK-poort groen is.
- Geauthenticeerde health-, profiel- en syncgateways ontvangen de actieve
  sessie expliciet per call; zij halen geen token uit globale mutable state.
- Asynchrone session restore, login en callbacktransities gebruiken een
  monotone accountcontextrevisie. Een late restore mag daardoor nooit een
  nieuwere login-, callback- of guestcontext overschrijven.
- Een geauthenticeerde healthresponse met HTTP `401` of `403` betekent een
  verlopen of ongeldige sessie, niet een offline of defecte backend. De client
  wist dan uitsluitend secure sessiemateriaal en actieve runtimestate, behoudt
  cache en pending operations en opent de re-authenticatieflow.
- Auth v1 ondersteunt e-mail/wachtwoordregistratie, verplichte verificatie,
  login, refresh, logout en recovery.
- De mobiele callback is `soulcasters://auth/callback` met PKCE, een
  gevalideerde eenmalige state en begrensde geldigheid.
- Wachtwoorden worden nooit opgeslagen of gelogd. Access tokens leven in
  geheugen. Refresh- en callbackmateriaal gebruikt Android Keystore of iOS
  Keychain; de Editor gebruikt alleen een niet-persistente developmentstore.
- Edge Functions verifiëren de JWT en leiden de actor daaruit af. Publieke
  responses gebruiken stabiele foutcodes en lekken geen SQL-, stack- of
  vendordetails.
- Hosted stagingdeployment vereist expliciete projectconfiguratie. Production
  blijft deployment-disabled totdat het projectplan, handmatige environment-
  goedkeuring en operationele prerequisites gereed zijn.

## Alternatieven

- Tokens in Easy Save: verworpen; encryptie van een save is geen secure
  session boundary.
- Een lokale/cloud-authidentiteit voor gasten: verworpen; gasten blijven lokaal.
- Service-rolekey in Unity voor eenvoudigere writes: verboden.
- Publieke clientwaarden in de gecommitte scene of een ScriptableObject:
  verworpen; dit maakt environments makkelijk verwisselbaar en kan keys via
  bronassets of reviewlogs verspreiden.

## Gevolgen

Zonder geldige environmentconfiguratie blijft handmatige Editor Play veilig in
guest/offline modus en meldt zij de ontbrekende setup. Een Player-build wordt
daarentegen fail-fast geblokkeerd, zodat een distributiebuild nooit ongemerkt
guest-only is. Stagingroundtrips en iOS-validatie zijn aparte exitgates en
kunnen niet door mocks worden vervangen.
