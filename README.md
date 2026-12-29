# Abysmal Security — workspace README

Status: workspace scaffold done (committed on `feat/workspace-scaffold`); owner scope decisions
recorded in `odd/tasks/scope-discussion.md`, remaining scope assessment pending. Public identity is
**confirmed by the owner**. No gameplay code exists yet, and the mod is not uploaded/published
to Steam Workshop (no repository `<url>` in About.xml, no `PublishedFileId.txt`; a public
GitHub repository now exists as source, see below). The workspace folder is
`AbysmalSecurity` (renamed by the owner from `SecuritySuite`).

Spec and task context: `odd/tasks/workspace-scaffold.md` (T1-T10, S1-S10).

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

Per the owner's recorded scope decisions (`odd/tasks/scope-discussion.md`), v1 is **safe zones +
logical threat detection and API + the function-ownership evaluation** (own feature / external
mod / out of scope). Save migration is a **clean break**. The defend-zone assigner is considered
for v1 only if it is still a good idea after the scope evaluation. Security gets its **own panel
first** (panel choice evaluated first; panel unification later only if it does not force
dependencies). There are **no hard cross-mod dependencies**, and APIs emerge only as each module
is approved. Normal zones and hunting stay in Abysmal Ordered Work. **No legacy maintenance
before publishing**; performance first with safe reading methods.

The function-ownership evaluation, existing-mods evaluation (credits and clean-room rules),
defend-zone viability and first-panel evaluation the owner asked for are in
`odd/tasks/scope-assessment.md` (proposal awaiting owner decisions, with its open questions).

The alerts / combat response / guard-patrol material preserved at the bottom of this README is
**ideas and open questions, not committed v1 scope**; promoting any of it needs a later explicit
owner decision.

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

Do **not** copy or port safe-zone or any gameplay code from Abysmal Ordered Work yet. Wait for
the Abysmal Ordered Work extraction handoff (save migration is already decided as a clean break,
see S3). The scaffold, mod identity and GitHub backup are done, and the scope assessment is
produced as a proposal in `odd/tasks/scope-assessment.md` (function-ownership evaluation, first
panel choice, existing-mods evaluation, defend-zone viability) with open questions for the owner.
Save migration is settled as a clean break and the extraction phase order is accepted with the
condition that any key change must be approved by the owner before continuing. No safe-zone or
gameplay code is copied until the assessment is settled.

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
