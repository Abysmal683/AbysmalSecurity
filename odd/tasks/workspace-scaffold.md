# Abysmal Security — workspace scaffold

Status: Done — scaffold committed as `bfbef4a` on `feat/workspace-scaffold`; T7 docs committed as `8178c4e` on `feat/workspace-scaffold`; no gameplay code yet (S9 still intentionally blocked). Public identity is confirmed by the owner (workspace folder `AbysmalSecurity`, renamed from `SecuritySuite`); scope decisions recorded in `odd/tasks/scope-discussion.md` and the scope assessment produced in `odd/tasks/scope-assessment.md` (T11 committed as `0a7e82d` on `feat/workspace-scaffold`) and decided by the owner's answers to its six questions plus the web licence research (T12 committed as `9834718` on `feat/workspace-scaffold`, decisions recorded there and in L11; no code extracted yet). packageId aligned to `Abysmal683.AbysmalSecurity` for the public GitHub repository `Abysmal683/AbysmalSecurity` (T8 committed as `b1b6619` on `feat/workspace-scaffold`); T9 Abysmal Ordered Work rename references committed as `f5cfec3` on `feat/workspace-scaffold`; the owner answered the 10 scope questions (T10, decisions recorded in `odd/tasks/scope-discussion.md` and L8) and Security owns remaining scope questions directly with the owner; T10 scope decisions and proposal update committed as `a66cdfb` on `feat/workspace-scaffold`. Scope decisions are recorded and the safe-zone extraction task document `odd/tasks/safe-zone-extraction.md` is ready (T13 committed as `039dc93` on `feat/workspace-scaffold`), awaiting the owner's go (not started; no code extracted yet); T15 scope decisions committed as `407d5c2` on `feat/workspace-scaffold`.
Related: `../../AbysmalOrderedWork/odd/tasks/mod-suite-roadmap.md`, `../../AbysmalOrderedWork/odd/tasks/core-extraction-evaluation.md`, `../../AbysmalFramework/AGENTS.md`, `../../AbysmalFramework/API.md`

## Specs

S1. Confirmed mod identity (owner-confirmed): About.xml `<name>Abysmal Security</name>`, `<author>Abysmal683</author>`, `<packageId>Abysmal683.AbysmalSecurity</packageId>`, `<modVersion>0.1.0</modVersion>`, `<supportedVersions><li>1.7</li></supportedVersions>`. Workspace folder is `AbysmalSecurity` (renamed by the owner from `SecuritySuite`). The packageId is aligned by owner decision to the Abysmal family convention `packageId = Abysmal683.<full mod name without spaces>` (as `Abysmal683.AbysmalFramework` and `Abysmal683.AbysmalOrderedWork`). Do not add a repository `<url>` or `PublishedFileId.txt` (the source repository is public at `https://github.com/Abysmal683/AbysmalSecurity`, but no Workshop page exists yet; not published).

S2. About.xml dependency: add `Abysmal683.AbysmalFramework` to `modDependencies` with `<displayName>Abysmal Framework</displayName>`, `<steamWorkshopUrl>steam://url/CommunityFilePage/3865877972</steamWorkshopUrl>`, `<downloadUrl>https://github.com/Abysmal683/AbysmalFramework</downloadUrl>`, and list `Abysmal683.AbysmalFramework` plus `Ludeon.RimWorld` in `loadAfter` (mirror `AbysmalOrderedWork/About/About.xml` structure). Add Harmony (`brrainz.harmony`) dependency/loadAfter only if/when Harmony is used — not now; record that note in the README.

S3. Scope source of truth (record in README): per the owner's new-day re-scoping message (L13), Abysmal Security's objective is to improve the **interface and logic without adding new objects, structures or entities**, complementing vanilla without breaking it (owner verbatim: "mejorar la interfaz y logica, sin agregar \"objectos,estructuras,entidades\" nuevas, si no que complementarlas sin romper el sistema vanilla."). Areas under investigation: **prisoners** (everything about them), **anomalies** (their handling in the same panel), **autonomous zones for defense and evacuation**, **dressing pawns via APIs** and **complementing mods for better combat behaviour**. Exclusions: **slaves** are NOT in the prisoner/anomaly category (colonist-equivalents who can rebel but are controllable); **medical/hospital extras only with AbysmalMedicine** (the untreatable-prisoner sick-bed example is left to AbysmalMedicine); no new structures/objects/entities. The new-areas scope definition and local + Steam mods review live in `odd/tasks/scope-prisoners-and-areas.md`; the owner answered Q1-Q7 (T15, L14): first cut = safe-zone extraction, then the prisoner/anomaly panel; panel = own Security tab with Work-tab-style search and one-click locate; capture = site arrest action with minimum requirement (target incapacitated or non-aggressive) and transport only if someone is available, vanilla prison behaviour unchanged; anomalies = view + status + warnings only (read-only vanilla state, adapted actions except feeding, no new structures); dressing = prisoners only (vanilla `Pawn_ApparelTracker` `Wear`/`TryDrop`, remove the forced-wear faction penalty); combat complement deferred pending detailed evaluation of Rules of Engagement 3809985752, Drafted AI 3546814024, AutoCombat 3677058122 and Drafted Auto-Combat 3546270076; Prisoner Management Panel 3523828989 investigated feature-by-feature first, then decide own/complement/own+interop, leaning to an own panel plus optional interop. The earlier decisions still apply: v1 starts from the whole safe-zone module (safe zones + logical threat detection + trigger/response config + API, owner answer 1) and the ready extraction task `odd/tasks/safe-zone-extraction.md` stays ready but not started; normal zones and hunting stay in Abysmal Ordered Work; save migration is a clean break; the defend-zone assigner is later (owner answer 2); the first panel for safe zones is the extracted `Dialog_ZoneManager` section + candidate/scope pickers opened from Security ModSettings (owner answer 3, option B), revisit an own tab only when a second Security module is approved; **no hard cross-mod dependencies**, APIs emerge only as each module is approved (**no adapter before v1**, owner answer 4); credits live in a README section only (owner answer 7) with a clean-room/no-code rule and S&D Continued's local `Source/` stays unread (owner answer 6); performance and safe reading methods always first (owner decision 10); no legacy maintenance before publishing (owner decision 7); alerts / combat response / guard-patrol stay out of v1 until a later explicit owner decision.

S4. Source layout: two csproj projects under `Source/` — a pure `Abysmal.Security.Core` project (net10.0, no RimWorld/Unity/Verse references, no package dependencies) and the RimWorld-referencing `Abysmal.Security` project that references Core by `ProjectReference`, references `Assembly-CSharp.dll`, `RimWorld.dll` and `UnityStubs.dll` via `$(RimWorldDir)` with `Private=false` (default `D:\SteamLibrary\steamapps\common\RimWorld`, overridable with `-p:RimWorldDir=...`), and references the sibling framework assembly at exact relative path `..\..\..\AbysmalFramework\Assemblies\Abysmal.Framework.dll` with `Private=false`. Never copy or bundle `Abysmal.Framework.dll` into `Assemblies/`. Both projects output to the mod's `Assemblies/` folder (`OutputPath ..\..\Assemblies`, no TFM subfolder, no deps file), mirroring `AbysmalOrderedWork`/`AbysmalFramework` conventions; `Abysmal.Security.Core` csproj lives in `Source/Abysmal.Security.Core/` and `Abysmal.Security` csproj in `Source/Abysmal.Security/`. No gameplay or safe-zone code is added.

S5. Tests project `Tests/Abysmal.Security.Tests/` is a console runner (no test framework packages) mirroring `AbysmalFramework/Tests/Abysmal.Framework.Tests/Program.cs`: it references only the pure Core project (no RimWorld references) and runs without game assemblies; it ends with the exact line `All Abysmal Security tests passed.` and a non-zero exit on any failure. Tests are contract/pure tests only (no invented domain behavior): About.xml identity and dependency contract per S1-S2, Core project stays RimWorld-free (no RimWorld/Unity/Verse references or usings in Core sources/csproj), localization parity for EN/ES/ESLat, `Assemblies/Abysmal.Framework.dll` is not bundled in the workspace output, and `Source/Abysmal.Security/Abysmal.Security.csproj` references Framework with `Private=false`.

S6. Localization: `Languages/English/Keyed/Abysmal.Security.xml`, `Languages/Spanish/Keyed/Abysmal.Security.xml`, `Languages/SpanishLatin/Keyed/Abysmal.Security.xml` with minimal keyed parity (UTF-8 declaration matching file bytes, same key set in all three, no empty values, no duplicates). Keys are `Abysmal.Security.*` only; do not introduce UI keys that no code uses. Add `scripts/verify-localization.ps1` adapted from `AbysmalFramework/scripts/verify-localization.ps1` for this mod's file name and key prefixes.

S7. `scripts/verify.ps1` (PowerShell, mirroring `AbysmalFramework/scripts/verify.ps1`): parameters `-Configuration` (default `Release`) and `-RimWorldDir` (default `$env:ABYSMALSECURITY_RIMWORLD_DIR`), `$ErrorActionPreference = "Stop"`. It first builds sibling `..\AbysmalFramework\Source\Abysmal.Framework.csproj` with explicit failure checks: fail with a clear message if the sibling directory or csproj is missing, fail with a clear message if that build exits non-zero, and fail if `..\AbysmalFramework\Assemblies\Abysmal.Framework.dll` is still missing after the build. Then it builds `Source\Abysmal.Security\Abysmal.Security.csproj`, runs the tests project requiring the marker `All Abysmal Security tests passed.`, runs localization verification, fails if `Assemblies\Abysmal.Framework.dll` exists in this workspace, and prints `Verification passed.` only on full success.

S8. Repo hygiene and docs: `.gitignore` ignores `bin/`, `obj/`, `.vs/`, `*.user`, `*.suo`, `*.pdb`, `*.cache`, `Thumbs.db`, `desktop.ini`, `Assemblies/`, `.codegraph/`, `.atl/`. Rewrite `README.md` to be the real workspace README: confirmed identity, scope source of truth per S3, dependency/build rules per S2/S4, build/test/verify commands per S7, reference to `odd/tasks/workspace-scaffold.md`, UI integration direction per S10, language/artifact conventions, and the existing idea/reference material kept clearly marked as ideas/open questions (not committed v1 scope).

S9. Do NOT copy or port safe-zone or any gameplay code from Abysmal Ordered Work yet. Wait for the Abysmal Ordered Work extraction handoff and owner confirmation of the save migration approach (clean break vs bridge). Report that block in the task notes.

S10. UI integration direction (document only, do not implement): no mod-to-mod hard UI calls; share a Framework/registry tab shell later only if the owner approves; Security may call `AbysmalOrderedWork.Services.EquipmentEmergencyApi.RequestEmergencyIntent(pawn, "Abysmal683.AbysmalSecurity")` later as an optional/soft compatibility adapter when Abysmal Ordered Work is loaded (no hard dependency; Abysmal Ordered Work must never reference Abysmal Security).

## Tasks

- T1 — About.xml identity/dependencies and repo hygiene/docs per S1, S2, S3, S8, S9, S10; route: writer; commit: bfbef4a — Done
- T2 — Source projects per S4 (pure Core + RimWorld project, Framework reference, no duplicate DLL); route: writer; commit: bfbef4a — Done
- T3 — Tests project and contract/pure tests per S5; route: writer; commit: bfbef4a — Done
- T4 — EN/ES/ESLat keyed parity and localization verifier per S6; route: writer; commit: bfbef4a — Done
- T5 — `scripts/verify.ps1` with sibling Framework build-first failure checks per S7; route: writer; commit: bfbef4a — Done
- T6 — Run `scripts/verify.ps1`, commit the scaffold work unit on the feature branch, record commit evidence; route: parent; commit: bfbef4a — Done
- T7 — Documentation update per S1, S3, S8, S10 and the owner scope request: README confirmed identity/workspace folder/status wording, `odd/tasks/scope-discussion.md` expected-scope discussion proposal, About.xml description wording, Log L4; route: writer; commit: 8178c4e — Done
- T8 — packageId alignment to `Abysmal683.AbysmalSecurity` (About.xml, tests, README, task doc) for the rename/GitHub prep work unit; route: writer; commit: b1b6619 — Done
- T9 — Update Abysmal Ordered Work rename references in README and scope docs (S3/S10); route: writer; commit: f5cfec3 — Done
- T10 — Record the owner's 10 scope decisions and update the scope proposal (`odd/tasks/scope-discussion.md`, S3, S8, README); route: writer; commit: a66cdfb — Done
- T11 — Produce the scope assessment doc per owner decisions 1/4/5/9 (`odd/tasks/scope-assessment.md`: function-ownership evaluation, existing-mods evaluation, defend-zone viability, panel evaluation, replace-vs-adapters deferral, open questions); docs only; route: writer; commit: 0a7e82d — Done
- T12 — Record the owner's answers to the six assessment questions and the web licence research (`odd/tasks/scope-assessment.md` owner-decisions section and §2-§8 sync; `odd/tasks/scope-discussion.md` confirmed interpretation flag and closed questions; S3 and README scope/credits sync); docs only; route: writer; commit: 9834718 — Done
- T13 — Prepare the ready-to-run safe-zone extraction task document (`odd/tasks/safe-zone-extraction.md`, phases 2-4, not started; `odd/tasks/workspace-scaffold.md` Status/Tasks/L12; README next-step and T1-T13 range); docs only; route: writer; commit: 039dc93 — Done
- T14 — New-areas scope definition and mods review (`odd/tasks/scope-prisoners-and-areas.md`: objective, areas, P1-P8, candidate elements [P], local + Steam mods review, Q1-Q6, evidence gaps; S3 rewrite; README S3/S9/credits/T1-T14); docs only; route: writer; commit: pending until the parent commits
- T15 — Record the owner's answers to Q1-Q7 (`odd/tasks/scope-prisoners-and-areas.md` owner decisions, affected sections and remaining work; S3 decided details; README S3 sync and T1-T15 range); docs only; route: writer; commit: 407d5c2 — Done

## Log

- L1: Owner-session message (peer session `01a26103-aa0c-758e-83b0-488bb53840eb`, correlation `c335b81467a94faf8acde54ef24706d1`), verbatim:

```
Owner asked me to evaluate your workspace name/scope and order the initial scaffold like Abysmal Framework. Read your SecuritySuite/README.md plus OrderedWork odd/tasks/mod-suite-roadmap.md and core-extraction-evaluation.md. Name evaluation: SecuritySuite is fine as internal workspace label, but public mod name should be Abysmal Security (packageId Abysmal683.Security, author Abysmal683) following Abysmal Framework/Ordered Work; keep folder SecuritySuite for now, owner may rename later. Scope source of truth: v1 = safe zones/threat evaluation/triggers/response migrated from Ordered Work + later defend-zone assigner; normal zones and hunting stay in Ordered Work; no hard cross-mod dependencies; optional adapters/APIs only; your README's alerts/combat response/guard-patrol are ideas/open questions, not committed v1 scope. Scaffold now (provisional identity pending owner confirmation): About/About.xml (name Abysmal Security, author Abysmal683, packageId Abysmal683.Security, modVersion 0.1.0, supportedVersions 1.7, modDependencies + loadAfter Abysmal683.AbysmalFramework with Workshop 3865877972 + GitHub URLs; add Harmony dependency/loadAfter if/when Harmony is used), Source csproj(s) with separate pure Core project if domain rules live there, RimWorld references (RimWorldDir), non-private Harmony reference if needed, Abysmal.Framework reference to ../../AbysmalFramework/Assemblies/Abysmal.Framework.dll Private=false (never bundle duplicate DLL), Tests project with pure core tests, Languages EN/ES/ESLat minimal keyed parity, scripts/verify.ps1 that builds sibling AbysmalFramework first with clear failure checks then builds/tests/localization, README/docs task plan, .gitignore/bin/obj. Do NOT copy safe-zone code yet: wait for OrderedWork extraction handoff and owner confirmation of save migration (clean break vs bridge). UI integration direction to keep in mind (do not bake in yet): no mod-to-mod hard UI calls; share a Framework/registry tab shell later if owner approves; Security may call OrderedWorkEquipmentEmergencyApi.RequestEmergencyIntent as optional compatibility adapter later if Ordered Work is loaded (Soft/direct optional; OrderedWork must not reference Security). Report scaffold files/build/test/localization evidence when ready; do not publish.
```

- L2: Parent decision: `SecuritySuite` initialized as a local Git repository with baseline `README.md` commit on `main` and feature branch `feat/workspace-scaffold` for the scaffold work unit. Identity remains provisional pending owner confirmation; no publish/push.

- L3: Evidence (writer `my98jmz9-1-8vwv`, parent spot check): RED `dotnet run --project Tests/Abysmal.Security.Tests/Abysmal.Security.Tests.csproj` exit 1 with 3 contract failures (missing About/About.xml, Languages English keyed file, Source/Abysmal.Security csproj) before artifacts existed; GREEN `pwsh scripts/verify.ps1` exit 0 — sibling Abysmal Framework built, Abysmal Security Core + mod built (0 warnings/0 errors), `All Abysmal Security tests passed.`, `Localization verification passed: 3 languages, 1 keys each, 0 code key(s) checked, 0 errors, 0 warning(s).`, `Verification passed.` Parent re-ran `pwsh -NoProfile scripts/verify.ps1`: exit 0, same marker lines; `Assemblies/` contains only `Abysmal.Security.dll`, `Abysmal.Security.Core.dll` and pdbs (no `Abysmal.Framework.dll`). Work unit committed as `bfbef4aeca37f550e9d7ef659ac93fe19a6ee9e2` (`bfbef4a`) on `feat/workspace-scaffold`. Risk: none. Not pushed, not published; owner confirmation of provisional identity and of the save-migration approach (clean break vs bridge) plus the Ordered Work extraction handoff remain open before any safe-zone code is copied.

- L4: Owner-session request (verbatim, session `01a26103-aa0c-758e-83b0-488bb53840eb`, correlation `7cba8d30086e43f4b0994f3c33da52da`):

```
Owner renamed your workspace folder to D:/RimWorld_ModProjects/AbysmalSecurity and asked to discuss the expected scope with you. Your scaffold report was lost on the owner side; I recovered it by reading odd/tasks/workspace-scaffold.md and re-ran pwsh -NoProfile scripts/verify.ps1 (exit 0; Abysmal Framework built, Abysmal.Security.Core/DLL built 0 warnings/0 errors; All Abysmal Security tests passed.; Localization verification passed: 3 languages, 1 keys each, 0 code keys checked, 0 errors/0 warnings; Verification passed). Scaffold commits bfbef4a + e78f4f6 on branch feat/workspace-scaffold verified. Please: (1) update stale README/task references from SecuritySuite/provisional to workspace folder AbysmalSecurity and public identity Abysmal Security / packageId Abysmal683.Security (owner renamed folder; treat identity as confirmed unless owner says otherwise); (2) prepare a concise expected-scope discussion proposal and record it in odd/tasks/scope-discussion.md (or update workspace-scaffold Log): v1 boundary (safe zones/threat evaluation/triggers/response + defend-zone later?), explicitly out of v1 (alerts/combat response/guard-patrol?), save migration choice clean break vs bridge, Ordered Work extraction source/phase list, optional integration via OrderedWork EquipmentEmergencyApi (Security calls Work only when loaded), and shared UI/tab shell in Abysmal Framework direction; list open questions for the owner. Do NOT extract/copy safe-zone code yet; docs only; commit documentation changes on your branch and report commit hash and summary via message to session 01a26103-aa0c-758e-83b0-488bb53840eb. No publish.
```

- L4 note: T7 documentation-only update applied (README confirmed identity and workspace folder `AbysmalSecurity`, About.xml description wording, new `odd/tasks/scope-discussion.md` expected-scope proposal); no SafeZone/Ordered Work code copied or extracted; S1 rewritten to confirmed identity, S8 identity wording adjusted to confirmed identity; L1-L3 kept verbatim as historical record; work unit committed as `8178c4ea4c4a1d55d2a673b16c5edfa815c6d24b` (`8178c4e`) on `feat/workspace-scaffold`; parent spot check `pwsh -NoProfile scripts/verify.ps1` exit 0 with `All Abysmal Security tests passed.` / `Localization verification passed ...` / `Verification passed.`; Risk: none; not pushed, not published.

- L5: Owner-session messages (verbatim, owner's Spanish). Request:

```
vale actualiza aqui todo lo necesario para el renombramiento y subilo al github para ya tenerlo asegurado. despues haremos una evaluacion del alcanze del mod.
```

Owner answers to the two decisions:

```
Alinear a Abysmal683.AbysmalSecurity
```

```
Público (AbysmalSecurity)
```

- L5 note: The owner confirmed the public GitHub repository `Abysmal683/AbysmalSecurity` (parent creates the remote and pushes) and chose to align the packageId to the Abysmal family convention: About.xml `<packageId>Abysmal683.AbysmalSecurity</packageId>`. Applied as T8 (About.xml, Tests expectation and stale message wording where the assertion stays unchanged, README identity/source repository, task doc); the existing contract test still forbids a repository `<url>` in About.xml and forbids `PublishedFileId.txt` because no Steam Workshop page exists. No gameplay or Ordered Work code copied; no changes to `Source/`, `scripts/` or `Languages/` (no script or keyed file compared the literal packageId; `Abysmal.Security.*` is the localization key prefix, unchanged).

- L5 evidence: Work unit committed as `b1b6619d643dee36233182e7f28b7c4d732fe9ee` (`b1b6619`) on `feat/workspace-scaffold` after native review lineage `review-c280a6ad7dc29590` approved and was acknowledged. Parent spot check `pwsh -NoProfile scripts/verify.ps1` exit 0 with `All Abysmal Security tests passed.` / `Localization verification passed ...` / `Verification passed.`; Risk: none; pushed with `main` and `feat/workspace-scaffold` to the public GitHub repository `Abysmal683/AbysmalSecurity` (`https://github.com/Abysmal683/AbysmalSecurity`); nothing published to Steam Workshop, no `<url>`, no `PublishedFileId.txt`.

- L6: Peer session message (verbatim):

```
FYI for your scope docs: owner chose FULL technical rename of Ordered Work. Final identifiers now on main (commits dabbc087, 8939d74c, 3e865a6b): display name Abysmal Ordered Work; packageId Abysmal683.AbysmalOrderedWork; assembly AbysmalOrderedWork.dll / Core; namespace root AbysmalOrderedWork; optional emergency intent API full name AbysmalOrderedWork.Services.EquipmentEmergencyApi (e.g. RequestEmergencyIntent(pawn, "Abysmal683.Security")); Config folder Config/AbysmalOrderedWork; install folder AbysmalOrderedWork. Update any references in your scope/README docs accordingly; do not add a hard dependency. Security identity Abysmal Security / Abysmal683.Security unchanged. Continue docs/scope proposal only, no safe-zone code yet.
```

- L6 note: Ordered Work rename references were updated in `README.md` and `odd/tasks/scope-discussion.md` (display name Abysmal Ordered Work, `AbysmalOrderedWork.Services.EquipmentEmergencyApi`, `AbysmalOrderedWork.dll`/Core paths, `Tests/AbysmalOrderedWork.Tests/Program.cs`) plus S3/S10 here; no hard dependency was added and no safe-zone code was copied. Security packageId stays `Abysmal683.AbysmalSecurity` per the owner's earlier explicit choice (`workspace-scaffold.md` L5, committed as `b1b6619`); the peer message's "Security identity Abysmal Security / Abysmal683.Security unchanged" is outdated and was not followed (it is recorded verbatim above). Sibling `main` has one later docs commit (`f584cc42`, folder rename lock) on top of `3e865a6b`; the sibling workspace folder on disk is still `../OrderedWork` so the cited relative doc paths are unchanged.

- L7: Second peer session message (verbatim):

```
Got your scope proposal commits 8178c4e + e32d49e. One correction after your commits: Ordered Work completed its full technical rename; update scope-discussion.md references from OrderedWork.Services.EquipmentEmergencyApi / OrderedWork.dll / old packageId to AbysmalOrderedWork.Services.EquipmentEmergencyApi / AbysmalOrderedWork.dll / packageId Abysmal683.AbysmalOrderedWork (roots/Config folder now AbysmalOrderedWork/Config/AbysmalOrderedWork). Use the confirmed Security packageId Abysmal683.AbysmalSecurity consistently if that is the owner-confirmed value recorded in workspace-scaffold L5 (note About.xml should match; verify not still Abysmal683.Security). Docs only; no extraction until owner answers Q1-Q4/scope questions. You can amend/commit on feat/workspace-scaffold and report.
```

- L7 evidence: T9 committed as `f5cfec3caa82fb11e76fcd9699c76b6dd00e483b` (`f5cfec3`) on `feat/workspace-scaffold` after native assessment reported passive risk (reviewDue false, non-executable docs only); parent spot check `pwsh -NoProfile scripts/verify.ps1` exit 0 (0 warnings/0 errors builds; `All Abysmal Security tests passed.`; `Localization verification passed: 3 languages, 1 keys each, 0 code key(s) checked, 0 errors, 0 warning(s).`; `Verification passed.`); About.xml packageId verified as `Abysmal683.AbysmalSecurity` (not `Abysmal683.Security`); Risk: none; pushed with `main` and `feat/workspace-scaffold` to origin `https://github.com/Abysmal683/AbysmalSecurity`; no extraction, no hard dependency. The rename references requested by this second peer message were already applied in T9 (`f5cfec3`); this follow-up records the message and the T9 commit evidence.

- L8: Owner-session peer message (verbatim):

```
Owner answered the 10 scope questions in odd/tasks/scope-discussion.md. Please record these decisions in your docs (scope-discussion/workspace-scaffold), update the scope proposal accordingly, and OWN the remaining scope questions directly with the owner from now on: ask the owner directly instead of routing scope discussion through session 01a26103 to avoid contaminating that session. Notify session 01a26103 ONLY when the safe-zone extraction cut actually starts or when a key change needs owner approval before continuing.

Owner decisions (Spanish original in parentheses):
1. v1 boundary: safe zones + logical detection and API + an evaluation of which functions will integrate as own features / external mods / out of scope (original: "safe zones + deteccion logica y api, + una evaluacion de que funcionens se integraran propia/mods externos/ no abarca."). Do not promote alerts/combat/guard into v1 now; include that evaluation in the scope assessment.
2. Save migration: clean break (original: "corte limpio").
3. Extraction phase order: accepted as proposed, BUT if there are key changes, the adjustment must be approved before continuing (original: "esta bien, pero si ahi cambios claves, esta aprobado el ajuste antes de seguir.").
4. Defend-zone assigner: consider adding it to v1 if it is still a good idea after the scope evaluation (original: "considero agregarlo a la v1, si es que aun es buena idea en la evaluacion de alcanze.").
5. UI/tab shell: first evaluate which panel it should be; yes a Security's own panel first, then later evaluate which panels can be unified without forcing dependencies (original: "primero ahi que evaluar cual seria el panel. pero si seria uno propio y luego ver cuales pueden unificarse sin forzar dependencias.").
6. Optional EquipmentEmergencyApi adapters/APIs: APIs should emerge only as each module is approved, so experimental things do not become legacy API (original: "las api deben surgir a medida que ya se aprueba un modulo, asi si algo esta en experimental, evitamos api legacy.").
7. First vertical slice / development approach: choose the minimum and expand/refactor, with the hard rule of not maintaining legacy until after publishing (original: "optaremos por lo minimo y se ira expandiendo y refactorizando, con la regla dura de no mantener legacy hasta despues de publicar.").
8. Autonomy levels: defer to the user; an explicit control and off button is useful to avoid uncomfortable cases (original: "difiere al usuario, un control y boton apagado es util para evitar casos incomodos.").
9. Replace vs adapters and compatibility targets: depends; cannot answer without observing the full scope (original: "depende. no puedo responderlo sin observar todo el alcanze."). Defer until scope evaluation.
10. Vanilla substrate/relations/performance: always prioritize performance and safe reading methods (original: "siempre priorizando el rendimiento y metodos seguro de lectura.").

Continue docs-only scope evaluation for now, no code extraction until scope questions are settled; notify session 01a26103 when the safe-zone cut begins.
```

- L8 note: owner decisions recorded in `odd/tasks/scope-discussion.md` (new section "Owner decisions (recorded)", plus §1-§7 updated and the function-ownership / panel / replace-vs-adapters / existing-mods assessment work listed); scope ownership rule recorded (ask the owner directly instead of routing scope discussion through session `01a26103`; notify session `01a26103` only when the safe-zone extraction cut starts or a key change needs owner approval before continuing); README S3 updated to the decided boundary; no code extracted, no About.xml/tests/scripts changes; docs-only, so the test-first policy does not apply to gameplay behavior.

- L8 evidence: T10 committed as `a66cdfb` (`a66cdfb3c4b8661e0c8b1b4877bcc491c1621660`) on `feat/workspace-scaffold`; native assessment reported passive risk (reviewDue false, docs only); parent spot check `pwsh -NoProfile scripts/verify.ps1` exit 0 (`All Abysmal Security tests passed.` / `Localization verification passed ...` / `Verification passed.`); Risk: none; pushed with `main` and `feat/workspace-scaffold` to origin `https://github.com/Abysmal683/AbysmalSecurity`; no code extracted.

- L9: Owner direct instruction (verbatim):

```
disculpa el aborto, procede a continuar donde quedo la peticion
```

- L9 note: T11 produced `odd/tasks/scope-assessment.md` (function-ownership table, existing-mods evaluation with credits/clean-room rules, defend-zone assigner viability recommendation, first-panel evaluation, replace-vs-adapters deferral, open questions for the owner, evidence gaps); `odd/tasks/scope-discussion.md` §7 now points to it as the concrete deliverable and README S3 links it. No code extracted, no About.xml/tests/scripts changes, docs only (test-first exception). Scope questions are owned directly with the owner; session `01a26103` is notified only when the safe-zone cut starts or a key change needs owner approval.

- L11: Owner's selected answer labels to the six open questions of `odd/tasks/scope-assessment.md` §7 (verbatim):

```
1. Interpretation of "deteccion logica y api" -> "Todo el módulo (recomendado)"
2. Defend-zone assigner -> "Más adelante (recomendado)"
3. First Security panel -> "Diálogo extraído + ajustes (recomendado)"
4. Adapters before v1 -> "Ninguno antes de v1 (recomendado)"
5. 9 mods without local copy -> "Permitir investigación web"
6. S&D Continued local copy -> "Solo metadatos, sin leer código"
7. Credits -> "Solo README"
```

- L11 note: the seven answers are recorded in `odd/tasks/scope-assessment.md` (new "Owner decisions on this assessment" section, §2-§8 synced) and `odd/tasks/scope-discussion.md` (interpretation flag confirmed, questions closed, §7 now the remaining work); web licence research was authorised (owner answer 5) and is done for the 9 mods without a local copy, with cited sources in `odd/tasks/scope-assessment.md` §3 (Achtung! MIT, Defensive Positions GPL-3.0, Avoid Friendly Fire GPL-3.0; the rest no licence stated); S&D Continued's local `Source/` stays unread (owner answer 6); credits live in README only (owner answer 7); no code extracted; scope is owned directly with the owner (session `01a26103` notified only when the safe-zone cut starts or a key change needs owner approval).

- L11 evidence: T11 committed as `0a7e82d` (`0a7e82dde1f154f374cf52e944368401501de46c`) and T12 as `9834718` (`9834718e5087b99a790869f91ad5c9a812de8ef7`) on `feat/workspace-scaffold`; native assessment for each reported passive risk (reviewDue false, docs only); parent spot check `pwsh -NoProfile scripts/verify.ps1` exit 0 (`All Abysmal Security tests passed.` / `Localization verification passed ...` / `Verification passed.`); Risk: none; pushed with `main` and `feat/workspace-scaffold` to origin `https://github.com/Abysmal683/AbysmalSecurity`; no code extracted.

- L12: Owner message (verbatim):

```
vale primero seria extraer safe zone y despues evaluar otros alcanzes, deja el task listo para depues, ya estoy agotado
```

- L12 note: the owner set the order — the safe-zone extraction comes first and the other scope evaluations come after it — and asked to leave the extraction task ready for later (he is done for today). Prepared `odd/tasks/safe-zone-extraction.md` (ready-to-run task document for phases 2-4, E-S1..E-S10, E1-E7, all tasks pending on the owner's go; **not started**, no code extracted or copied), updated this Status line and README next-steps/task range (T1-T13). T13 is docs-only (test-first exception).

- L12 evidence: T13 committed as `039dc93496bad609fba32ec68c844a8e201c7240` (`039dc93`) on `feat/workspace-scaffold`; native assessment reported passive risk (reviewDue false, docs only); Risk: none; pushed with `main` and `feat/workspace-scaffold` to origin `https://github.com/Abysmal683/AbysmalSecurity`; extraction task ready and NOT started, awaiting the owner's go.

- L13: Owner message (verbatim, new-day re-scoping):

```
nuevo dia, vengo a organizar esto.
ya se sabe algunos elementos que se ivan a implementar, pero no definimos el alcanze.
primero cual es el objectivo del mod?:
mejorar la interfaz y logica, sin agregar "objectos,estructuras,entidades" nuevas, si no que complementarlas sin romper el sistema vanilla.
security abarcara por ahora estas areas para ir investigando:
todo sobre los prisioneros, zonas autonomas en defensa y evacuacion, usar apis para vestir, complementar mods para mejorar el comportamiento en combate.
necesito que revises mods relacionados en steam y los ya descargados.
algunas caracteristica especificas no ordenadas son.
panel para listar prisioneros y anomalias por separado por tipo, permite visualizarlos y libera algunas acciones: gestionar el trato(alimenticio,medicinal basico y  como tratarlos), conocer su estado de salud basico. si son anomalias practicamente lo mismo adaptado a ellos exepxo la alimentacion.
facil busqueda gracias a la interuez igual que work tab, que con un toque se localizen.
capturar prisioneros sin necesidad de meterlo a la carcel, las anomalias por su comportamiento, si necesitan sser llevado a una celda.
permitir vestir de manera mas comoda los prisioneros, esto facilitando su cuidados.
los exclavos no entran en esta categoria, son equivalente a colonos que se pueden rebelar, pero son controlables.
si notas, la mayoria de problemas que yo considere esta relacionado al sistema mas util de rimworld para obtener recursos y poblacion, pero esta escazamente controlado.
caracteristica extras sobre medicina y hospitales no quisiera agregarlo sin el mod relacionado...
pero me interesaria un mejor control, por ejemplo si un prisionero tiene un problema de salud no tratable, no deberia estar en cama para enfermos siempre, provoca que otro prisionero que si lo necesite no pueda usarlo, pero es un tema tan raro que lo dejare para abysmalMedicine para ajustar esos casos.
si podes investigar mas elementos que podria entrar en security sin agrgar estructura ni objecto seria util. y mods que podriamos complementar para un mejor comportamiento.
```

- L13 note: new-day re-scoping recorded. Objective: interface/logic layer over existing vanilla systems, **no new objects/structures/entities**; areas under investigation broadened to prisoners (everything about them), anomalies, autonomous zones for defense and evacuation, dressing via APIs, and combat behaviour complement. Created `odd/tasks/scope-prisoners-and-areas.md` (proposal awaiting owner decisions: objective, areas, P1-P8, researched candidates [P], local + Steam mods review, Q1-Q6, evidence gaps); rewrote S3; README S3/S9/credits/task-range updated. Research done locally (~216 mods scanned via `About.xml`, ~12 relevant) and on Steam (bounded); licences mostly "no licence stated" -> ideas only; no code copied or extracted. The safe-zone extraction task `odd/tasks/safe-zone-extraction.md` stays ready but NOT started; the new message does not state the order of the first cut, left as open owner question Q1. Docs-only (test-first exception).

- L14: Owner's answers to the seven questions of `odd/tasks/scope-prisoners-and-areas.md` (verbatim):

```
Q1 First cut: "Safe zones primero" (previous decision stands: extract the safe-zone module first, then the prisoner/anomaly panel).
Q2 Prisoner Management Panel 3523828989: custom answer verbatim: "primero investigar todo lo que ofrece, de ahi decidir si hacer uno propio mas famili friendly, o complementarlo o tener uno propio y permitir agregar ese. posiblemente la ultima para asi dar libertad si hay mejores opciones."
Q3 Panel shape: "Pestaña propia con búsqueda" (own Security tab, Work-tab style list of prisoners and anomalies, search and one-click locate; MainButtonDef + MainTabWindow).
Q4 Capture without prison cell: custom answer verbatim: "basandome en un mod, arrestas en el sitio con una accion. y despues se traslada si hay alguien disponible. para arrestrarlo debe cumplir el requerimiento minimo "estar incapacitado o no agresivo". esto permite capturar gente derribada o si estan calmadas sin llevarlas directa a la prision, esta ultima tiene su comportamiento vanilla, si un prisionero capaz de caminar esta suelto, tratara de uir."
Q5 Anomalies scope: "Vista + estado + avisos (recomendado)" (list entities by type, show containment/study/platform status, adapted actions except feeding, warn when transport to a cell is needed; read-only vanilla state; no new structures).
Q6 Combat complement: "Evaluar primero" (no decision yet; evaluate the combat mods in detail before deciding what to complement).
Q7 Dressing scope: "Solo prisioneros" (prisoners only; Pawn_ApparelTracker Wear/TryDrop; remove the faction penalty when forcing wear).
```

- L14 note: T15 recorded the owner's Q1-Q7 answers in `odd/tasks/scope-prisoners-and-areas.md` (Status updated; new "Owner decisions (recorded)" section; P1-P8, candidate elements, duplicates rule, impact section, evidence gaps and the remaining work list after the decisions synced) and synced S3 plus README S3/task range (T1-T15). Decisions: first cut stays the safe-zone extraction (`odd/tasks/safe-zone-extraction.md`, starts on owner go), then the prisoner/anomaly panel design (own Security tab with search/locate); Prisoner Management Panel 3523828989 investigated feature-by-feature before deciding own/complement/own+interop, leaning own panel plus optional interop; capture as a site arrest action with minimum requirement (incapacitated or non-aggressive) and transport only if someone is available, vanilla prison behaviour unchanged; anomalies view + state + warnings only; combat complement deferred pending detailed evaluation of Rules of Engagement 3809985752, Drafted AI 3546814024, AutoCombat 3677058122 and Drafted Auto-Combat 3546270076; dressing prisoners only with `Pawn_ApparelTracker` `Wear`/`TryDrop` and forced-wear faction penalty removed. No code changed or extracted; docs-only (test-first exception). Commit pending until the parent commits.

- L14 evidence: T15 committed as `407d5c2288b11bed308941d727f6732612d50cb2` (`407d5c2`) on `feat/workspace-scaffold`; native assessment reported passive risk (reviewDue false, docs only); Risk: none; pushed with `main` and `feat/workspace-scaffold` to origin `https://github.com/Abysmal683/AbysmalSecurity`; no code extracted.
