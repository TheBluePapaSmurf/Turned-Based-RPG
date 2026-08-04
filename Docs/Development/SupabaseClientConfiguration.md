# Lokale Supabase-clientconfiguratie

De gecommitte Bootstrap-scene bevat bewust geen URL of key. Editor Play Mode
leest publieke clientconfiguratie tijdelijk in het Unity-proces; een Player-build
injecteert dezelfde gevalideerde waarden alleen in de scene-kopie in de build.
Bronassets en EditorPrefs worden niet met deze waarden gevuld.

## Eenmalige lokale setup

1. Kopieer `.env.example` in de repositoryroot naar `.env.local`.
2. Vul `SOULCASTERS_SUPABASE_URL` en
   `SOULCASTERS_SUPABASE_PUBLISHABLE_KEY` in. Alleen een moderne
   `sb_publishable_`-key is toegestaan.
3. Laat `SOULCASTERS_SUPABASE_ENVIRONMENT` op `Development` staan voor het
   huidige ontwikkelproject.
4. Kies in Unity
   `Tools > Soul Casters > Configuration > Validate Local Supabase Client`.
   Het resultaat noemt alleen environment en host; de key wordt nooit gelogd.

De reeds gebruikte `NEXT_PUBLIC_SUPABASE_URL` en
`NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY` blijven als compatibele aliassen
ondersteund. Definieer niet beide naamsets met verschillende waarden.

## Editor, tests en builds

- Handmatige Editor Play Mode laadt de genegeerde `.env.local` automatisch in
  tijdelijke procesvariabelen en wist die bij terugkeer naar Edit Mode.
- Batch Edit/Play-tests laden het lokale bestand bewust niet. Daardoor doen
  tests geen echte netwerkcalls en blijft de gecommitte lege Bootstrap-fallback
  deterministisch testbaar.
- Android-, iOS- en Windows-playerbuilds stoppen vóór de build wanneer URL,
  publishable key of environment ontbreekt of ongeldig is.
- CI kan in plaats van een bestand de procesvariabelen
  `SOULCASTERS_SUPABASE_URL`, `SOULCASTERS_SUPABASE_PUBLISHABLE_KEY` en
  optioneel `SOULCASTERS_SUPABASE_ENVIRONMENT` aanleveren.

Een publishable key is publieke clientconfiguratie, maar wordt desondanks niet
gecommit of gelogd. `sb_secret_`, service-role-, database- en legacykeys zijn
verboden in de Unity-client.
