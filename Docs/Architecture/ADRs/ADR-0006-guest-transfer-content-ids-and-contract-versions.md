# ADR-0006 — Guesttransfer, content-ID's en contractversies

- Status: Accepted
- Datum: 2026-07-31
- Bijgewerkt: 2026-08-02 voor Wave 3
- GDD: ACC-001, ACC-004, ACC-005, ACC-006, TEC-004, SAV-007, CHR-001 t/m
  CHR-009, WRL-002, WRL-003, WRL-008, WRL-011, WRL-012 en WRL-019;
  daarnaast PLY-001, SOU-001 t/m SOU-013, SUM-001 t/m SUM-007, GEM-001 t/m
  GEM-009 en REW-001 t/m REW-006
- Criteria: foundationrelevante criteria van ACC-001/004/006 en SAV-007;
  ACC-005 is in Wave 0 expliciet deferred

## Context

Gasten moeten direct lokaal kunnen starten. Een latere permanente accountlink
mag geen lokaal gemanipuleerde waarde importeren of bestaande cloudprogressie
overschrijven. Mobiele contracts en content hebben bovendien stabiele IDs en
versies nodig.

## Besluit

- Een guestprofile heeft een lokale UUIDv4 en bestaat uitsluitend in ES3.
  Capabilities blokkeren cloudsave, Arena, premium spending en purchases.
- Guestlinking gebruikt versie-1 `preview` en `commit` met UUIDv4 migration- en
  operation-ID's. Het raw ES3-bestand wordt nooit geüpload.
- Als een doelaccount al officiële progressie bevat, wint clouddata. De speler
  kan annuleren of bewust met cloud doorgaan; er is geen automatische merge of
  lokale overschrijving.
- Na doorgaan wordt de guestsave lokaal gearchiveerd. Zij wordt niet automatisch
  verwijderd en kan alleen via een latere expliciete actie worden gewist. Een
  gearchiveerde identiteit wordt niet opnieuw als actieve guest hervat; een
  volgende gueststart krijgt een nieuwe lokale UUID en bewaart het bestaande
  archief onder zijn onveranderlijke guest-ID.
- Wave 1 breidt guestlink additief uit met uitsluitend servergevalideerde
  appearance/combat-style, elementen/loadout en niet-economische
  campaignstate. Rewards, premium/economy, purchases, Souls, enemy defeats en
  Arena-state blijven uitgesloten.
- Wave 3 houdt officiële collection- en progressiewaarde permanent-account-
  only. SoulInstances, Soul-/Soulcaster-XP, fragments, Soul Coins, Soul Stones,
  Gems, summoning en rewards worden niet uit een guestprofile geïmporteerd. Een
  guest kan de campaign blijven spelen maar krijgt voor deze systemen geen
  officiële mutatie of rewardticket.
- Bij bestaande betekenisvolle cloudprogressie wint cloud. De gueststate wordt
  pas lokaal gearchiveerd nadat commit én het daaropvolgende authoritative
  accountsnapshot zijn bevestigd.
- Gepubliceerde content-ID's zijn onveranderlijke lowercase namespaced slugs
  `domain.category.key`. Profiel-, operation- en batch-ID's zijn UUIDv4;
  serverrevisions zijn monotone niet-negatieve integers.
- Wave-1-prototypecontent gebruikt expliciete `prototype`-IDs. Deze IDs worden
  later nooit stilzwijgend canonieke content; vervanging vereist een expliciete
  contentmigratie.
- Schema-, contract- en serverconfigversies zijn positieve integers. Requests
  noemen hun contractversie en versiegevoelige writes noemen de gebruikte
  serverconfigversie.
- De versie-1-endpoints blijven `health-v1`, `profile-v1`, `progress-sync-v1`
  en `guest-link-v1`. `profile-v1`, `progress-sync-v1` en `guest-link-v1`
  krijgen uitsluitend additieve Wave-1-velden en behouden bestaande
  Wave-0-velden.
- `profile-v1` blijft compatibel; `profile-v2` voegt Soulcasterlevel, XP, zes
  Gem Slot-koppelingen en Wave-3-readmodels additief toe. De nieuwe Wave-3-
  endpoints vereisen een permanente accountcapability en wijzigen
  `guest-link-v1` niet.
- `profile.soulcaster.create` is online-only en moet serverbevestigd zijn
  voordat een permanent account de campaign betreedt. Een guest-Soulcaster
  blijft lokaal totdat een geldige guestlink is bevestigd.
- Definitieve accountverwijdering, consent- en retentieregels blijven deferred
  totdat leeftijd, privacygrondslagen, bewaartermijnen en wettelijke
  uitzonderingen expliciet zijn goedgekeurd.

## Alternatieven

- Automatisch guest- en clouddata mergen: verworpen zonder domeinvalidators.
- Tijdstempelgebaseerd overschrijven: verworpen wegens manipulatie- en
  dataverliesrisico.
- C#-typenamen als persisted IDs: verworpen omdat refactors externe contracts
  niet mogen hernoemen.

## Gevolgen

ACC-004 kan in Wave 1 de hierboven begrensde, niet-economische gameplaydata
importeren. ACC-005 krijgt geen schijnimplementatie. Nieuwe content- of
operationtypes vereisen een eigenaar, validator, contractversie en traceerbare
tests.

ADR-0009 maakt de Wave-3-uitsluiting bewust permanent voor deze release. Een
latere overdracht van Souls, Gems, currencies, XP of rewards uit gueststate
vereist een nieuw besluit; het bestaande guestlinkcontract wordt niet
stilzwijgend verbreed.
