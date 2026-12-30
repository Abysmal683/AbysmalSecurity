# Abysmal Security — safe-zone extraction cut (ready-to-run task)

Status: **IN PROGRESS — started on the owner's go (owner message 2); E0/E1 first; no code committed yet.** Covering phases 2-4 of the extraction plan; scope decisions are recorded in `odd/tasks/scope-assessment.md` and `odd/tasks/scope-discussion.md`. Preparing this task was docs-only.
Related: `../../AbysmalOrderedWork/odd/tasks/mod-suite-extraction-and-ui-plan.md` (phases 2-4, inventory), `../../AbysmalOrderedWork/odd/tasks/core-extraction-evaluation.md` (MOVE/KEEP split), `../../AbysmalOrderedWork/odd/tasks/safe-zone-assigner.md` (implemented safe-zone surface), `../AbysmalOrderedWork/odd/tasks/defend-zone-assigner.md`, `odd/tasks/scope-assessment.md` (§2 rows 1-3, §4, §5 option B), `odd/tasks/scope-discussion.md` (owner decisions 1-10, §3-§5), `odd/tasks/workspace-scaffold.md` (S3, S4-S7, S9, S10).

## Specs

- **E-S1 (order, owner decision 3):** the extraction phase order is accepted: phases 2-4 of `mod-suite-extraction-and-ui-plan.md` (Core rules+tests, runtime/persistence, UI/settings cleanup), followed by verification. **Hard condition:** any key change needs owner approval before continuing.
- **E-S2 (clean break, owner decision 2):** save migration is a clean break. No bridge or migration reader; Abysmal Ordered Work stops reading its safe-zone save fields; Security starts with new defaults (`[Home]` default list, enabled Off) per `safe-zone-assigner.md` Round 48.
- **E-S3 (v1 scope, owner answer 1):** v1 = the whole safe-zone module: safe zones + logical threat detection + trigger/response config + API (`scope-assessment.md` §2 rows 1-3).
- **E-S4 (first panel, owner answer 3):** the first Security panel is the extracted safe-zone dialog section + candidate/scope pickers, opened from Security ModSettings (§5 option B); no Security main tab yet, and no assumption of a Framework tab shell (Framework has none).
- **E-S5 (clean-room):** clean-room implementation; credits live in README only; never copy code from other mods (`scope-assessment.md` §3, §7(a)).
- **E-S6 (no hard cross-mod dependencies):** Abysmal Ordered Work is never referenced from Security; any optional API only later, none before v1 (owner answer 4, decision 6); EquipmentEmergencyApi adapter NOT in this cut.
- **E-S7 (performance, owner decision 10):** performance first with safe reading methods: event-driven, no per-tick full-map scans; cached per-map threat snapshots.
- **E-S8 (no legacy before publish, owner decision 7):** no legacy maintenance before publishing; minimum first, expand/refactor after.
- **E-S9 (existing workspace contract):** keep pure `Abysmal.Security.Core` (no RimWorld/Unity/Verse references), the RimWorld `Abysmal.Security` project, the `Tests/Abysmal.Security.Tests` console runner printing `All Abysmal Security tests passed.`, EN/ES/ESLat keyed parity under `Abysmal.Security.*` keys, `scripts/verify.ps1` green, and never bundle `Abysmal.Framework.dll`.
- **E-S10 (peer coordination):** notify session `01a26103` when this safe-zone cut actually starts (and if a key change needs owner approval before continuing); record commit evidence per task.
- **E-S11 (module/function switches with dependency hierarchy, owner message):** every module and every function can be disabled at runtime (a switch per module and per function); switches are hierarchical: when node A depends on node B, disabling B turns off its dependents first in dependency order (ordered shutdown), and a dependent cannot be enabled while its dependency is off. The pure switch graph (nodes, dependencies, ordered disable cascade, enable guard) lives in `Abysmal.Security.Core` with pure tests; the runtime maps switches to mod settings/module gates; no legacy maintenance before publishing (E-S8).

## Source inventory

From `scope-discussion.md` §4 and `scope-assessment.md` (verify exact counts at extraction time; `core-extraction-evaluation.md`/`safe-zone-assigner.md` still spell pre-rename `OrderedWork.*` names; current sibling layout is on `main`):

- **Core (MOVE to `Abysmal.Security.Core`):** `Source/AbysmalOrderedWork.Core/SafeZoneRules.cs` + `.Effective.cs`, `.Scope.cs`, `.Zones.cs`; Security-specific parts of `ZoneFeatureRules.cs` and safe-zone gates. **KEEP in Abysmal Ordered Work:** `ZonePolicyRules.cs` and normal-zone integration.
- **Runtime/persistence (MOVE to `Abysmal.Security`):** `Source/Services/SafeZoneService*.cs` (~2.6k lines: `.cs`, `.Lifecycle.cs`, `.Resolution.cs`), `Source/Services/SafeZoneApi.cs`, `Source/Config/SafeZoneStore.cs` (~675 lines), shared `ZoneAssignmentService*.cs` safe-zone parts. Abysmal Ordered Work keeps normal-zone service parts.
- **UI (MOVE safe-zone parts to `Abysmal.Security`):** `Dialog_ZoneManager*.cs` safe-zone section (`.SafeZones` + safe-zone rows), `Dialog_WorkControlDetails.Zone.Safe.cs`, `Dialog_SafeZoneCandidatePicker.cs`, `Dialog_SafeZoneScopePicker.cs`. Normal-zone parts (`Dialog_ZoneManager.List/.MapActions`, `Dialog_WorkControlDetails.Zone(.Normal/.Clipboard)`, `Dialog_ZonePicker.cs`) stay in Abysmal Ordered Work.
- **Localization:** ~75 keys (exact files/keys not itemized in the source docs).
- **Tests:** ~50 safe-zone tests living in `Tests/AbysmalOrderedWork.Tests` (suite entry `Program.cs`; specific test names not itemized in the source docs).

## Tasks

Tasks expand as development proceeds (owner message 2).

- **E0 — Module/function switch core (before E1).** Route: writer. Status: pending (next); commit: pending. Steps: implement the pure switch graph in `Abysmal.Security.Core` (nodes for modules/functions, dependency edges, ordered disable cascade, enable guard, deterministic ordering) with pure tests in `Tests/Abysmal.Security.Tests` (E-S11); safe-zone modules/functions register their nodes in later tasks.
- **E1 — Move pure Core rules + tests.** Route: writer. Status: pending — starts on owner go; commit: pending. Steps: move the `SafeZoneRules*.cs` files and Security-specific `ZoneFeatureRules`/safe-zone gate pieces into `Abysmal.Security.Core` (no RimWorld/Unity/Verse references, no Equipment/Clothes/Schedule/Focus types); move their pure tests into `Tests/Abysmal.Security.Tests`; emit test-first RED/GREEN evidence; keep `ZonePolicyRules.cs` in Abysmal Ordered Work.
- **E2 — Move runtime/persistence with clean break.** Route: writer. Status: pending — starts on owner go; commit: pending. **KEY CHANGE gate:** confirm the approach with the owner before continuing if it deviates from the plan. Steps: move `SafeZoneService*`, `SafeZoneApi`, `SafeZoneStore` and shared safe-zone `ZoneAssignmentService` parts into `Abysmal.Security` using Security's own save/config; no migration reader (clean break, E-S2); make Abysmal Ordered Work stop reading its safe-zone save fields; keep event-driven triggers/periodic cache (E-S7).
- **E3 — Move UI + ModSettings entry.** Route: writer. Status: pending — starts on owner go; commit: pending. Steps: move the safe-zone dialog section, candidate/scope pickers and per-pawn safe-zone section; strip normal-zone parts (they stay in Abysmal Ordered Work); open the safe-zone dialog from Security ModSettings only (no Security main tab, no Framework tab shell assumption; E-S4).
- **E4 — Localization keys + parity.** Route: writer. Status: pending — starts on owner go; commit: pending. Steps: carry the ~75 safe-zone keys into `Languages/{English,Spanish,SpanishLatin}/Keyed/Abysmal.Security.xml` under `Abysmal.Security.*` names; run `scripts/verify-localization.ps1` parity; no unused UI keys (E-S9).
- **E5 — Strip safe-zone from Abysmal Ordered Work.** Route: writer (in the Abysmal Ordered Work repo as its own task/commit). Status: pending — starts on owner go; commit: pending. **Key-change approval required (owner decision 3).** Steps: remove safe-zone fields/keys/tests/docs from Abysmal Ordered Work after Security owns them; keep normal zones and hunting intact.
- **E6 — Optional integration.** Route: writer (only if a module is approved). Status: pending — starts on owner go; commit: pending. Currently **none approved**; the `EquipmentEmergencyApi` adapter is NOT in this cut (E-S6). Skip unless a later explicit owner approval names a module.
- **E7 — Verify both mods standalone + evidence.** Route: writer. Status: pending — starts on owner go; commit: pending. Steps: run each repo's verify script standalone (Abysmal Security `pwsh -NoProfile scripts/verify.ps1`; Abysmal Ordered Work equivalent); confirm no cross-mod references; record commit evidence per task (E-S10).

## Verification requirements

- Test-first RED/GREEN per task with observed evidence; every moved safe-zone test green in `Tests/Abysmal.Security.Tests` (marker `All Abysmal Security tests passed.`).
- `pwsh -NoProfile scripts/verify.ps1` exit 0 with the three markers (`All Abysmal Security tests passed.`, `Localization verification passed...`, `Verification passed.`).
- Localization EN/ES/ESLat keyed parity passes (`scripts/verify-localization.ps1`).
- No bundled `Assemblies/Abysmal.Framework.dll`; no Skin/Unity/RimWorld/Verse references in `Abysmal.Security.Core`.
- Performance rule (event-driven, no per-tick full-map scans, cached threat snapshots) checked in review.

## Explicitly out of this cut

Defend-zone assigner; alerts; autonomous combat response; guard/patrol; medicine/triage; external-mod adapters/APIs (including `EquipmentEmergencyApi`); and the later scope evaluations the owner deferred ("despues evaluar otros alcanzes").

## Risks and gates

- Any key change needs owner approval before continuing (E-S1, owner decision 3); E2 approach deviation and E5 stripping both hit this gate.
- Clean break consequence: existing safe-zone config (lists, per-map overrides, per-pawn overrides, restore memories) is not migrated; players/tests lose configured lists on first Security save.
- Peer session `01a26103` is notified only when this cut actually starts (not now); nothing is published.
- Exact file/key/test counts are from the source docs and must be verified at extraction time (pre-rename names in some sibling docs).

## Log

- L1: Owner message (verbatim):

```
vale primero seria extraer safe zone y despues evaluar otros alcanzes, deja el task listo para depues, ya estoy agotado
```

- L1 note: Owner set the order (safe-zone extraction first; other scope evaluations after) and asked to leave the extraction task ready for later because he is done for today. This document was prepared docs-only and is **not started**; no code extracted or copied. Related scope records updated in `odd/tasks/workspace-scaffold.md` (T13, L12, Status) and `README.md` (Blocked / next steps, task-doc range T1-T13).

- L2: Owner message (verbatim):

```
vale, podriamos continuar entonces. a medida del desarollo se amplia los task.
podes empezar con el de safe zone.
sugiero que cada modulo o funcion se pueda desactivar de paso, jerarquia, si uno depende de otra, se apaga en orden.
```

- L2 note: the owner gives the go (`vale, podriamos continuar entonces`): the safe-zone extraction cut starts now; new requirement recorded as spec E-S11 + task E0 (module/function switches with dependency hierarchy: every module and function can be disabled at runtime, disabling a dependency turns off its dependents first in dependency order, a dependent cannot be enabled while its dependency is off; pure switch graph in `Abysmal.Security.Core` with pure tests); tasks expand as development proceeds (note added in Tasks); Status moved to IN PROGRESS; peer session `01a26103` to be notified that the cut starts (E-S10). Docs-only so far; no code committed yet; E0/E1 next.
