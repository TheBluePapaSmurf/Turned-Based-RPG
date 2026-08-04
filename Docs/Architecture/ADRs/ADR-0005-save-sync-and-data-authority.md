# ADR-0005 — Save, sync en data-authority

- Status: Accepted
- Datum: 2026-07-31
- Bijgewerkt: 2026-08-01 voor Wave 1
- GDD: SAV-001 t/m SAV-009, ONL-004, CHR-001 t/m CHR-009, WRL-002,
  WRL-003, WRL-008, WRL-011, WRL-012, WRL-016 en WRL-019
- Criteria: relevante save-, sync- en authoritycriteria van deze features

## Context

Easy Save 3 moet snelle startup, device-instellingen, gueststate en tijdelijke
offline data ondersteunen zonder officiële online waarde te worden.

## Besluit

- `ISaveAuthority` publiceert immutable `ProfileStateSnapshot`-instanties met
  `DeviceLocal`, `Cached`, `Pending`, `Confirmed` of `Unavailable`.
- Supabase wint voor permanente accountstate; device settings blijven lokaal
  authoritative. Device timestamps beslissen nooit een officieel conflict.
- ES3-data wordt gescheiden in device settings, guest state,
  environment/account-scoped cache en pending operations. Tokens staan nooit
  in ES3.
- Cache-envelope versie 1 bevat schema-, environment-, account-, revision-,
  tijd- en integriteitsmetadata. Corrupte of incompatibele data wordt
  herstelbaar geïsoleerd en overschrijft geen cloudstate.
- `ProgressSyncService` is single-flight en volgt: sessie herstellen,
  server-snapshot ophalen, pending batch aanbieden, outcomes verwerken,
  definitieve snapshot ophalen en cache vervangen.
- Alle acht allowlisted profiel- en campaignmutaties zijn queue-only, ook
  wanneer netwerk beschikbaar is. Alleen `profile.soulcaster.create` blijft
  online-only en moet serverbevestigd zijn voordat Campaign start.
- Een identity-scope bezit exact een `ISaveAuthority`, full-profilecache,
  `IPendingSyncRequestSignal` en pending adapter. Bootstrap deelt diezelfde
  instanties met Wave 1; een tweede adapter op hetzelfde ES3-pad is verboden.
- `IPendingOperationEnqueuer` materialiseert een immutable draft en kent onder
  een adaptergate atomisch de accountbrede sequence en base revision toe. Bij
  mutable intentions blijft de expliciet door de caller geobserveerde base
  revision ongewijzigd. Alleen monotone intentions mogen naar de actuele
  confirmed authority-revision worden genormaliseerd. Location-coalescing valt
  onder dezelfde gate.
- Na een eigen verwerkte batch wordt eerst het hoogste confirmed full snapshot
  duurzaam gecachet en opnieuw geselecteerd. Daarna vervangt een enkele
  storegate-transactie de volledige queue: retained intentions worden veilig
  gerebased of gepruned en accepted replay-anchors worden in dezelfde persist
  verwijderd. De authority wordt voor gate-release bijgewerkt. Een crash of
  savefout voor deze replacement laat de originele accepted operations
  byte-identiek staan voor idempotente replay; er bestaat geen apart
  rebase/remove-crashvenster.
- Alleen `Accepted.resultingRevision` is een causale eigen revision. Een
  `Conflict`- of `Rejected`-revision is uitsluitend een observatie van
  serverstate. Wanneer de daarna geselecteerde confirmed revision hoger is dan
  de eigen causale revision, wint cloud voor retained mutable intentions en
  hun dependents; retained monotone intentions worden server-side opnieuw
  gevalideerd. Een onverwacht monotone conflict krijgt hoogstens een direct
  begrensde retry en blijft anders via het pending-syncsignaal live.
- Outcomes zijn `Accepted`, `Rejected`, `Conflict`, `Pending` en `Unknown` en
  kunnen additief een stabiele foutcode en resulting revision bevatten. Alleen
  een definitieve outcome verwijdert een operation.
- `IPendingOperationWriter` is een afzonderlijke write-port. Het bestaande
  read/remove-storecontract verandert niet.
- De Wave-1-offlineallowlist bestaat uitsluitend uit
  `profile.element.activate`, `profile.skill-loadout.replace`,
  `profile.element.unlock-from-source`, `campaign.area.unlock`,
  `campaign.checkpoint.activate`, `campaign.location.update`,
  `campaign.door.open` en `campaign.teleporter.unlock`.
- Generieke skillgrants, enemy-defeat-, reward-, economy-, purchase- en
  willekeurige world-statewrites zijn offline niet toegestaan.
- De in Wave 0 voorlopige syncpolicy is voor Wave 1 herbevestigd: maximaal
  100 operations, maximaal zeven dagen oud, maximaal twintig per batch,
  vijftien seconden requesttimeout, maximaal vijf pogingen, jitter/backoff tot
  dertig seconden en negentig dagen idempotencyretentie.
- Zeven dagen en vijf pogingen zijn persistente deliverygrenzen, niet per-app-
  sessie tellers. Expired of exhausted operations en hun lokale dependents
  worden definitief lokaal afgehandeld, nooit meer aangeboden en ook niet meer
  over een offline runtime-snapshot geprojecteerd.
- Een bekend operation-ID met exact dezelfde type/payloadhash wordt voor de
  stale-revisiongate gereplayed. Hergebruik met een andere payload blijft
  `idempotency_payload_mismatch`; een gemengde replay/nieuwe stale mutable batch
  muteert niets.
- De lokale enqueuer behandelt een crashreplay van hetzelfde stabiele
  operation-ID en dezelfde canonical intention idempotent als `AlreadyQueued`.
  Type, mutable base, payload, dependencies en overige canonical velden moeten
  overeenkomen; de adapter-genormaliseerde base van een monotone intention en
  retrymetadata behoren niet tot de caller-intention.
- Herhaalde offline `campaign.location.update`-writes worden lokaal tot de
  nieuwste captured waarde samengevoegd. Een oudere suspendjournal-replay kan
  een nieuwere queued location nooit overschrijven; een gelijke timestamp
  vereist dezelfde stable ID en canonical intention. Andere operations worden
  niet stilzwijgend weggegooid of herschreven.
- Monotone unlock/open-events worden bij stale state opnieuw server-side
  gevalideerd. Mutabele locatie-, element- en loadoutwrites vereisen de exacte
  base revision; bij conflict wint het Supabase-snapshot.
- `SAV-009` toont afzonderlijk connectivity, backendservice, sessie en sync,
  plus laatste bevestigde sync, pending count, retry en logoutwaarschuwing.
  `Gesynchroniseerd` verschijnt alleen na serverbevestiging.
- De generic full-profilecache en dedicated campaigncache zijn revision-
  monotone. Offline Campaign kiest de hoogste geldige confirmed revision;
  onbekende nieuwere cacheschema's worden nooit overschreven. Iedere online
  writer leest na replacement opnieuw de gedeelde cache en publiceert/retourneert
  uitsluitend het zo geselecteerde hoogste snapshot.
- Logout annuleert en joint eerst de volledige accountscope. Daarna lopen
  pending-queue- en full-profilecachecleanup via de gates van exact de gedeelde
  store-instanties. Campaigncache, creator-draft, transition- en suspendjournal
  van alleen die environment/accountscope worden eveneens verwijderd; guest- en
  devicebestanden en data van andere accounts blijven intact.

## Alternatieven

- Volledige lokale snapshot uploaden: verworpen als onvalideerbaar.
- Laatste timestamp wint: verworpen omdat de deviceklok onbetrouwbaar is.
- Parallelle syncpipelines: verworpen wegens ordering- en duplicatierisico.

## Gevolgen

Economy-, purchase-, Soul- en Arena-operations worden niet vooruit ontworpen.
De Wave-1-policy en allowlist zijn nu vastgelegd; uitbreiding vereist een nieuw
expliciet besluit en servervalidator. Late async responses zijn aan
environment/accountcontext gebonden en mogen geen nieuwe actieve state
overschrijven.
