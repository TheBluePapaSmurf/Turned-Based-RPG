# Dependency approval register — Wave 0

De projecteigenaar heeft deze set goedgekeurd als onderdeel van het Wave-0-plan.
Alle versies blijven vastgepind; een upgrade of vervanging is een nieuw besluit.

| Dependency | Versie | Rol | Bereik | Status / adoptiepoort |
| --- | --- | --- | --- | --- |
| Unity Editor | 6000.4.8f1 | Engine | Gehele client | Vast; andere versie vereist toestemming |
| Input System | 1.19.0 | Touch/toetsenbordinput | Client | Bestaand en actief |
| Universal Render Pipeline | 17.4.0 | Rendering | Client | Bestaand; globale pipelinewijziging buiten Wave 0 |
| Unity Test Framework | 1.6.0 | Edit/Play Mode-tests | Tests | Bestaand en actief |
| Unity Localization | 1.5.12 | EN/NL spelertekst | Presentation | Toevoegen; Addressables alleen transitief |
| Addressables | transitief bij Localization 1.5.12 | Localization-runtime | Presentation | Geen game-assetloading zonder nieuw besluit |
| Unity Newtonsoft JSON | 3.2.2 | Versieerbare cache/HTTP-DTO's | Infrastructure | Toevoegen |
| Microsoft.Unity.Analyzers | 1.26.0 | First-party statische analyse | `SoulCasters.*` assemblies | Via root MSBuild-config; vendor/generated uitgesloten |
| Supabase CLI | 2.110.0 | Lokale migrations/functions/tests | Repositorytooling | Project-scoped devdependency |
| Supabase C# | 1.4.0 kandidaat | Auth/Functions/client | Supabase adapter | Niet opnemen totdat Editor + Android ARM64 IL2CPP + iOS + staging + lifecyclepoort groen is |
| UnityWebRequest | Unity 6000.4 module | Dunne Supabasefallback | Supabase adapter | Actief zolang C# SDK-poort niet groen is |

UniTask, een DI-container, SQLite en aanvullende frameworks zijn niet
goedgekeurd of nodig voor Wave 0.

