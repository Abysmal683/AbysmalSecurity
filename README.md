# Abysmal Security — workspace README

Status: workspace scaffold done (committed on `feat/workspace-scaffold`); owner scope decisions
recorded in `odd/tasks/scope-discussion.md` and the scope assessment decided in
`odd/tasks/scope-assessment.md` (owner answers to the six questions plus web licence research; no
code extracted yet). Public identity is
**confirmed by the owner**. No gameplay code exists yet, and the mod is not uploaded/published
to Steam Workshop (no repository `<url>` in About.xml, no `PublishedFileId.txt`; a public
GitHub repository now exists as source, see below). The workspace folder is
`AbysmalSecurity` (renamed by the owner from `SecuritySuite`).

Spec and task context: `odd/tasks/workspace-scaffold.md` (T1-T24, S1-S10).

## Mod identity

- Name: **Abysmal Security**
- Author: `Abysmal683`
- packageId: `Abysmal683.AbysmalSecurity` — aligned to the Abysmal family convention
  `packageId = Abysmal683.<full mod name without spaces>` (like `Abysmal683.AbysmalFramework`
  and `Abysmal683.AbysmalOrderedWork`)
- modVersion: `0.1.0`
- supportedVersions: `1.7`
- About file: `About/About.xml`
- Source repository (public): `https://github.com/Abysmal683/AbysmalSecurity` — no Steam
  Workshop page exists yet (unpublished), so About.xml keeps no `<url>` and no
  `PublishedFileId.txt` exists

## Scope source of truth (S3)

Per the owner's new-day re-scoping message (`odd/tasks/workspace-scaffold.md` L13) and the decided
scope definition `odd/tasks/scope-prisoners-and-areas.md` (owner answered Q1-Q7), the mod objective
is to improve the **interface and logic without adding new objects, structures or entities**,
complementing vanilla without breaking it: a control/interface/logic layer over existing vanilla
systems plus optional compatibility adapters, not new buildings, items, pawns or world objects.
Areas under investigation: **prisoners** (everything about them), **anomalies** (view + status +
warnings only, adapted actions except feeding, no new structures), **autonomous zones for defense
and evacuation**, **dressing via APIs** (prisoners only) and **complementing mods for better combat
behaviour** (deferred pending evaluation). Explicit exclusions: **slaves** are not in the
prisoner/anomaly category (colonist-equivalents who can rebel but are controllable);
**medical/hospital extras only with AbysmalMedicine**; no new structures/objects/entities. Decided
details: first cut stays the safe-zone extraction (`odd/tasks/safe-zone-extraction.md`, starts on
the owner's go), then the prisoner/anomaly panel as an own Security tab with Work-tab-style search
and one-click locate; capture is a site arrest action requiring the target to be incapacitated or
non-aggressive with transport only if someone is available (vanilla prison behaviour unchanged);
combat complement is **decided** against Rules of Engagement 3809985752 (analysis, overlap table and
recorded owner answers Q1-Q4 in `odd/tasks/analysis-rules-of-engagement.md`): RoE covers stances,
loadouts, squads, guards, bodyguards, dual-wield, walk-and-fire and overwatch, so Security **does not
duplicate** it, RoE stays **independent** (no adapter, no Harmony added by Security), the combat
complement stays at **zones/evacuation/orders** level with no own combat AI, and the defend-zone
assigner stays a later candidate; Drafted AI 3546814024, AutoCombat 3677058122 and Drafted
Auto-Combat 3546270076 remain under detailed evaluation; value stays in zones/evacuation/orders plus
prisoner/anomaly/dressing; Prisoner
Management Panel 3523828989 is investigated feature-by-feature first before deciding
own/complement/own+interop, leaning to an own panel plus optional interop.

The earlier recorded decisions (`odd/tasks/scope-discussion.md`, `odd/tasks/scope-assessment.md`
"Owner decisions on this assessment") still apply: v1 starts from **the whole safe-zone module**
(safe zones + logical threat detection + trigger/response config + API), with the ready extraction
task `odd/tasks/safe-zone-extraction.md` (not started); normal zones and hunting stay in Abysmal
Ordered Work; save migration is a **clean break**; the defend-zone assigner is **later**; the first
safe-zone panel is the **extracted safe-zone dialog section + candidate/scope pickers, opened from
Security ModSettings** (option B), revisit an own Security tab only when a second Security module
is approved; **no hard cross-mod dependencies**, APIs emerge only as each module is approved (**no
adapter before v1**); credits live in a README section only with a clean-room/no-code rule and the
local S&D Continued `Source/` stays unread; performance and safe reading methods always first; no
legacy maintenance before publishing; alerts / combat response / guard-patrol stay out of v1 until
a later explicit owner decision.

The function-ownership evaluation (own feature / external mod / out of scope), existing-mods
evaluation (licence evidence and clean-room rules), defend-zone viability and first-panel
evaluation are in `odd/tasks/scope-assessment.md` (decisions recorded; §7 lists the remaining work
after the decisions).

Every module and function has a disable switch with dependency-ordered shutdown (E-S11, `odd/tasks/safe-zone-extraction.md`): disabling a dependency first turns off its dependents in dependency order, and a dependent cannot be enabled while its dependency is off.

The alerts / combat response / guard-patrol material preserved at the bottom of this README is
**ideas and open questions, not committed v1 scope**; promoting any of it needs a later explicit
owner decision.

## Credits

Per the owner's decision (credits in README only, no in-game credits screen), the mods below are
credited for **ideas and reference only**. **No code is copied**; every implementation is
clean-room (same rule as Abysmal Ordered Work). Licence notes are from the web check recorded in
`odd/tasks/scope-assessment.md` §3.

- **AAAA — Allowed Area Automatic Adapter** (seeki, Workshop 3264193512): allowed-area automation
  on threat. Redistribution of its mod data is prohibited; no licence file; ideas only.
- **Search and Destroy** (Roolo, Workshop 1467764609), **Search and Destroy Continued**
  (MemeGoddess, Workshop 3232242247), **Search and Destroy - Reworked** (Workshop 3812804328):
  auto-combat response/pursuit. No licence stated; the local S&D Continued `Source/` is not read
  (metadata only).
- **Animals Search and Destroy** (Workshop 2716194645): animal combat automation. No licence stated.
- **MoreAlerts** (Workshop 2324527518): alert taxonomy. No licence stated.
- **Better Pawn Control** (Workshop 1541460369): emergency policies. No licence stated on the
  pages found.
- **Achtung!** (pardeike/Brrainz, Workshop 730936602; 1.7 port 3825140646): command UX. MIT.
- **Defensive Positions** (UnlimitedHugs; fork 3550360467, 1.7 unofficial 3847611223): guard
  positioning. GPL-3.0 — ideas only, cannot be code-reused in a non-GPL mod.
- **Run and Gun** (Roolo) / **TacticOwl** (OwlChemist, Workshop 2936140288, removed from
  Workshop): shoot-while-moving and tactical mobility. No licence stated.
- **Avoid Friendly Fire** (falconne, Workshop 1134165362; 1.6 port 3532871145): targeting safety.
  GPL-3.0 — ideas only, cannot be code-reused in a non-GPL mod.
- Additional related mods reviewed for the new areas (credits for ideas only): Prisoner Management
  Panel, Prison Labor, Prison Expanded, Arrest Here, Colony Manager overview tab, Amazing Areas,
  Don't Put Yourself in Danger!, I'm Trying To Save You!, Rules of Engagement, Drafted AI,
  AutoCombat, Avoid Friendly Fire. No licence stated for the newly listed mods in the review;
  Avoid Friendly Fire is GPL-3.0 as recorded above.
- **Rules of Engagement** (asunib/AsuRim, Workshop 3809985752): combat/organisation overhaul of
  player-controlled pawn AI (stances, loadouts, squads, guards, bodyguards, dual-wield,
  walk-and-fire, overwatch). Credited for **ideas only**; **no licence stated** (DLL only, no
  source); it recodes Run-and-Gun / Search-and-Destroy / Dual-Wield functionality (plus Simple
  Sidearms/Guarding Pawns inspiration) and is **incompatible with those mods**. It stays **fully
  independent** of Abysmal Security (owner decision: no adapter, no hard dependency, and Security
  adds **no Harmony** dependency for it) and Security does not duplicate its features; analysis in
  `odd/tasks/analysis-rules-of-engagement.md`. Simple Sidearms is **incompatible** with RoE and
  replaced by RoE's own loadout/sidearm system, and Security's dressing stays prisoners-only on
  vanilla apparel APIs (`Pawn_ApparelTracker`).

## Dependencies (S2)

- Hard dependency: `Abysmal683.AbysmalFramework` (displayName `Abysmal Framework`,
  Workshop `steam://url/CommunityFilePage/3865877972`, GitHub
  `https://github.com/Abysmal683/AbysmalFramework`) declared in `modDependencies` and
  `loadAfter`.
- `loadAfter` also lists `Ludeon.RimWorld`.
- Harmony (`brrainz.harmony`) is **not** declared yet. Add it to `modDependencies`/`loadAfter`
  only when Harmony is actually used.

## Source layout and build rules (S4)

- `Source/Abysmal.Security.Core/Abysmal.Security.Core.csproj`: pure `net10.0` project with no
  RimWorld/Unity/Verse references and no package dependencies. Domain rules will live here when
  they exist; no behavior code is added in this scaffold.
- `Source/Abysmal.Security/Abysmal.Security.csproj`: `net10.0` RimWorld mod project.
  - `ProjectReference` to the pure Core project.
  - RimWorld references via `$(RimWorldDir)` (`Assembly-CSharp.dll`, `RimWorld.dll`,
    `UnityStubs.dll`) with `Private=false`. Default `RimWorldDir` is
    `D:\SteamLibrary\steamapps\common\RimWorld`; override with `-p:RimWorldDir=...`.
  - Framework reference at exact relative path
    `..\..\..\AbysmalFramework\Assemblies\Abysmal.Framework.dll` with `Private=false`.
  - Both projects write to `Assemblies/` (`OutputPath ..\..\Assemblies`, no TFM subfolder, no
    dependency file), mirroring Abysmal Ordered Work / Abysmal Framework
    (`AbysmalOrderedWork`/`AbysmalFramework` assembly and project naming).
  - **Never copy or bundle `Abysmal.Framework.dll` into this workspace's `Assemblies/`.**
- `Tests/Abysmal.Security.Tests/` is a framework-free console runner that references only the
  pure Core project and runs without RimWorld assemblies. It prints
  `All Abysmal Security tests passed.` on success and exits non-zero on failure. Tests are
  contract/pure tests only (no invented domain behavior).

## Build, test and verify

Run from the workspace root:

- Build sibling framework first (required by the mod reference):
  `dotnet build ..\AbysmalFramework\Source\Abysmal.Framework.csproj`
- Build the mod (builds Core too):
  `dotnet build Source\Abysmal.Security\Abysmal.Security.csproj`
- Run contract tests:
  `dotnet run --project Tests\Abysmal.Security.Tests\Abysmal.Security.Tests.csproj`
  (expected final line: `All Abysmal Security tests passed.`)
- Verify localization only:
  `pwsh scripts/verify-localization.ps1`
- Full verification:
  `pwsh scripts/verify.ps1`
  - Parameters: `-Configuration` (default `Release`) and `-RimWorldDir` (default
    `$env:ABYSMALSECURITY_RIMWORLD_DIR`).
  - Builds sibling `..\AbysmalFramework\Source\Abysmal.Framework.csproj` first with explicit
    failure checks (missing directory/project, non-zero build exit, missing
    `Abysmal.Framework.dll` after build).
  - Builds `Source\Abysmal.Security\Abysmal.Security.csproj`, runs tests and requires the
    marker `All Abysmal Security tests passed.`, runs localization verification, fails if
    `Assemblies\Abysmal.Framework.dll` exists in this workspace, and prints
    `Verification passed.` only on full success.

`Assemblies/` is build output and is git-ignored (see `.gitignore`).

## Language and artifact conventions (S6, S8)

- Keyed localization lives at:
  - `Languages/English/Keyed/Abysmal.Security.xml`
  - `Languages/Spanish/Keyed/Abysmal.Security.xml`
  - `Languages/SpanishLatin/Keyed/Abysmal.Security.xml`
- UTF-8 XML declaration must match file bytes; all three languages must have the same key set,
  no empty values, and no duplicate keys. Keys are `Abysmal.Security.*` only; do not introduce
  UI keys that no code uses.
- `.gitignore` mirrors `AbysmalFramework` conventions: `bin/`, `obj/`, `.vs/`, `*.user`,
  `*.suo`, `*.pdb`, `*.cache`, `Thumbs.db`, `desktop.ini`, `Assemblies/`, `.codegraph/`,
  `.atl/`.
- Localization and tests accompany behavior changes; docs stay in sync with contracts.

## UI integration direction (S10 — document only, not implemented)

- No mod-to-mod hard UI calls.
- Share a Framework/registry tab shell later only if the owner approves.
- Security may call
  `AbysmalOrderedWork.Services.EquipmentEmergencyApi.RequestEmergencyIntent(pawn, "Abysmal683.AbysmalSecurity")`
  later as an optional compatibility adapter when Abysmal Ordered Work is loaded (optional/soft
  adapter only; Abysmal Ordered Work must never reference Abysmal Security; no hard
  dependency).

## Blocked / next steps (S9)

Next: the **safe-zone extraction cut** (`odd/tasks/safe-zone-extraction.md`, phases 2-4 of the
extraction plan) is **in progress** (started on the owner's go): **E0** (pure module/function switch
graph, requirement E-S11, `Source/Abysmal.Security.Core/ModuleSwitches.cs` + 13 pure tests) is
**done** (`152d24d`); **E1** (pure safe-zone Core rules + tests: all `SafeZoneRules` partial files
+ `SafeZoneBindings.cs` + `SafeZoneFeatureRules.cs` + `SafeZoneSwitches.cs`) is **done**
(`33c0523` slice 1/3, `df7bca6` slice 2/3, `f7cba26` slice 3/3); **E2** (runtime/persistence
with clean break: `AbysmalSecurityMod`/settings/log, own save models +
`AbysmalSecurityGameComponent`, `SafeZoneStore`, `SafeZoneApi`, `SafeZoneAssignmentService`,
evaluation/resolution, lifecycle/triggers; owner approved the E2 KEY-CHANGE gate for the
separation: no Security -> Abysmal Ordered Work reference, normal-zone hooks decoupled,
`SafeZoneApi` drops the normal-zone methods) is **complete** (`81f9cdc`, `bac1a8d`, `a501635`);
**E3a** (safe-zone dialog + candidate/scope pickers + ModSettings entry, 83 keys EN/ES/ESLat) is
**done** (`7879e7e`, review `review-21f3c8eea13661a3` approved; advisory `R3-001`: UI coverage is
static source-contract only); and **E3b** (public `SafeZoneConsumerApi` for hierarchical
consumption with preference by optional consumers; owner E3 decision "E3a diálogo + E3b API
(recomendado)") is **done** (`79c4574`, review `review-01dc5e6be77e4c99` approved; advisory
`R2-001`: single `ErrorOnce` key in `Execute<T>`); E4 is covered by the E3a keys
(`verify-localization` passes, 84 keys each, 83 code keys checked). Runner: 99 tests (counted
from `Run("` lines). Security runtime is compile-verified (`scripts/verify.ps1`) and
contract-tested, but **not runtime-validated in-game** (no RimWorld execution harness; UI coverage
is static source-contract only). Abysmal Ordered Work is untouched. **Next: E5** strip safe zones
from Abysmal Ordered Work is an owner-approved key change for the Ordered Work repo, handed off to
the Abysmal Ordered Work agent (owner chose "Lo hace el agente de Ordered Work") via
`odd/tasks/orderedwork-e5-handoff.md` — the contract covering what Security now owns, the
`SafeZoneConsumerApi` surface and soft-adapter rules, the Ordered Work removal footprint, the
clean break and the verification requirements — followed by **E7** verify both mods standalone.
Task range T1-T24. Tasks expand as development proceeds. The scope assessment decisions are
recorded in `odd/tasks/scope-assessment.md`
(function-ownership evaluation, first panel choice, existing-mods evaluation, defend-zone
viability, plus the owner's answers) and the prisoner/anomaly panel questions Q1-Q7 are answered in
`odd/tasks/scope-prisoners-and-areas.md`. Any key change needs owner approval before continuing;
peer session `01a26103` is notified at cut start. Save migration is settled as a clean break and
the extraction phase order is accepted with that key-change approval condition. The scaffold, mod
identity and GitHub backup are done.

## Ideas and open questions (not committed v1 scope)

The material below is the original idea/reference list kept for context. It is **not committed
v1 scope**. Committed v1 scope is defined in "Scope source of truth (S3)" above.

### Earlier vision notes (ideas)

Make it easier to guide colonists through chaos and make them a little more autonomous, while
keeping a focused scope.

Themes (ideas, not committed v1 scope):

1. **Evacuation / allowed-area automation** in response to threats.
2. **Autonomous combat response** with manual override.
3. **Awareness / alerts** for threats and map problems.
4. **Emergency policies** (work, schedule, outfits, areas, drugs) if integrated.
5. **Guard/patrol/defensive positions** only if they stay within the focus.

Non-goal: a full combat-AI overhaul or a parallel job system.

### Reference mods (ideas / reference only)

| Mod | Workshop | Versions | Role / why it matters |
|---|---|---|---|
| **AAAA (Allowed Area Automatic Adapter)** | 3264193512 | 1.6; updated Nov 2025 | Automatically switches allowed areas on threat onset: raiders, manhunter packs, predator attacks, hostile pods, mechanoid clusters, insect hives. Uses paired names `name` / `name#safe`; restores after threat. Lightweight; compatible Better Pawn Control. License: verify. |
| **Search and Destroy** (Roolo) | 1467764609 | 1.6 (old) | Toggle auto-attack for drafted pawns; uses vanilla AI; manual orders still possible; separate melee/ranged buttons. Original author allows code/icon use but not exact copies; verify. |
| **Search and Destroy (Continued)** | 3232242247 | 1.5/1.6 | Continued version; Harmony; no HugsLib. |
| **Search and Destroy - Reworked** | 3812804328 | 1.6/1.7 | Independent rework; Harmony; API; current 1.7 reference. |
| **MoreAlerts** | 2324527518 | 1.4/1.6-ish; discontinued | Rich alert taxonomy: hostiles by race, doors, hot/cold, predators, rockets, downed foreigners, escaping prisoners, immunity/fatal conditions, bleed death, rest until healed, building damage, fire, power, etc. **No license** on repo per comments -> ideas only, from scratch. |
| **Better Pawn Control** | 1541460369 | 1.6/1.7? | Policies for work/schedule/outfits/areas/drugs/food; emergency button; MIT. Good reference for emergency policies. |
| **Achtung!** | (verify) | 1.6 | Manual draft/command UX; reference only. |
| **Defensive Positions** | (verify) | 1.6 | Guard/defensive position assignment; adjacent. |
| **Run and Gun / Tacticowl** | (verify) | 1.6/1.7? | Combat movement/auto-engage; adjacent; Tacticowl bundles Search and Destroy. |
| **Animals Search and Destroy** | 2716194645 | 1.6 | Extends S&D to animals; reference. |
| **Avoid Friendly Fire** | (verify) | 1.6 | Targeting safety; adjacent. |

### Earlier candidate scope list (ideas only, not committed v1 scope)

- **Threat board / alerts**: hostiles by type, downed friendlies, fire, prisoners escaping,
  temperature, power, immunity/fatal conditions, building damage.
- **Evacuation profiles**: civilian/child/pet areas; soldier areas; `safe` pairs; restore
  after threat.
- **Autonomous response**: toggle for drafted/ranged/melee; manual override always wins;
  undraft disables.
- **Emergency policies**: optional BPC integration; do not duplicate its policy engine.
- **Guard/patrol**: only if it stays lightweight; assign positions/areas, no full tactical AI.
- **Integration**: Abysmal Ordered Work roles (security/guard/doctor), MedicineSuite (triage/rescue),
  but no hard dependencies.

### Open questions

1. Is the scope **combat/evacuation + alerts**, or **integral map safety** (fire, infestations,
   temperature, prisoners, animals, health)?
2. Autonomy levels: Observe / Suggest / Semi / Auto? Manual override always wins.
3. Replace AAAA/S&D/MoreAlerts, or provide a hub/adapters?
4. Which vanilla systems are the substrate: allowed areas, alerts, lord/job system, drafting,
   think trees?
5. UI: alert board, response profiles, area pairs, patrol/guard posts, map overlays?
6. Compatibility: AAAA, S&D, MoreAlerts, Better Pawn Control, Achtung!, Combat Extended,
   Tacticowl.
7. Relation to Abysmal Ordered Work and MedicineSuite: separate mods with optional bridges.
8. Performance: event-driven, no per-tick scans; cache threats; avoid full-map scans.

### Principles

- From scratch. No code copying from AAAA/MoreAlerts (license unclear/no license), S&D
  (permission limits), or others.
- Vanilla substrate; no parallel AI/job system.
- Manual override always wins; no forced actions without opt-in.
- Additive first: alert board/evacuation profiles; no vanilla tab replacement.
- Soft dependencies/adapters; no hard dependency.
- Performance: threat events, caches, no per-tick full-map scans.
- Credits for ideas; clean-room implementations.

### Licensing notes

- AAAA: license not confirmed; verify before reuse; likely patterns only.
- Search and Destroy (Roolo): code/icon use allowed with restrictions; no exact copies; verify.
- S&D Continued/Reworked: verify licenses; reworked preserves upstream notices.
- MoreAlerts: no license; ideas only.
- Better Pawn Control: MIT.
- Others: verify; clean-room preferred.

### Earlier next-step ideas (not committed v1 scope)

- Read local downloads' `About.xml`, source/Defs, and licenses.
- Decide scope: combat/evacuation + alerts first vs integral map safety.
- Pick the first vertical slice: threat board + evacuation profile + manual override.
- Define autonomy levels and emergency policy integration.
- Prototype only after scope is clear.
