# Abysmal Security — safe-zone extraction cut (ready-to-run task)

Status: **IN PROGRESS — E0 done (`152d24d`); E1 complete (slices `33c0523`, `df7bca6`, `f7cba26`); next E2 runtime/persistence.** Started on the owner's go (owner message 2). Covering phases 2-4 of the extraction plan; scope decisions are recorded in `odd/tasks/scope-assessment.md` and `odd/tasks/scope-discussion.md`. Preparing this task was docs-only.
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

- **E0 — Module/function switch core (before E1).** Route: writer. Status: **Done — commit `152d24d`** (`152d24dcca94fd5cb7d3e269f0ecd0e6711d1efb`). Steps: implement the pure switch graph in `Abysmal.Security.Core` (nodes for modules/functions, dependency edges, ordered disable cascade, enable guard, deterministic ordering) with pure tests in `Tests/Abysmal.Security.Tests` (E-S11); safe-zone modules/functions register their nodes in later tasks. Evidence: `Source/Abysmal.Security.Core/ModuleSwitches.cs` (`SwitchNodeKind`, `EnableResult`, `ModuleSwitchGraph`: dependency validation, default-on, ordered disable cascade dependents-first, enable guard) + 13 pure tests; test-first RED (missing namespace) -> GREEN; `pwsh -NoProfile scripts/verify.ps1` exit 0 with the three markers; reviewed via native review lineage `review-044d1363df224783` approved and acknowledged. `SafeZoneSwitches.cs` (E1a) registers the safe-zone switch nodes (module, threat detection, threat cache, triggers, response, restore).
- **E1 — Move pure Core rules + tests.** Route: writer. Status: **Done — slices `33c0523` (E1a), `df7bca6` (E1b), `f7cba26` (E1c)**. Steps: move the `SafeZoneRules*.cs` files and Security-specific `ZoneFeatureRules`/safe-zone gate pieces into `Abysmal.Security.Core` (no RimWorld/Unity/Verse references, no Equipment/Clothes/Schedule/Focus types); move their pure tests into `Tests/Abysmal.Security.Tests`; emit test-first RED/GREEN evidence; keep `ZonePolicyRules.cs` in Abysmal Ordered Work. Native stop note: E1 was first attempted as one candidate (4,122 changed lines) and the native review provider **stopped review start with `lens_context_budget_exceeded`** (no review authority created); the continuation is to split it into smaller reviewable commits, so E1 is now three slices:
  - **E1a — Slice 1 (done).** Route: writer. Status: **Done — commit `33c0523`** (`33c05230a4ac1106f952880d0d98d964c3f22a9f`). Files: `Source/Abysmal.Security.Core/SafeZoneBindings.cs` (142 lines), `SafeZoneFeatureRules.cs` (80), `SafeZoneSwitches.cs` (30), `SafeZoneRules.cs` (842) + `Tests/Abysmal.Security.Tests/Program.cs` (+913 lines, 47 tests in the runner). Reviewed via native review lineage `review-151a7f2b55fbcf4c` approved and acknowledged. Slice-1 line-371 note: `SafeZoneRules.IsEnabled` inlines `hasMapOverride` instead of calling `UseMapOverride(hasMapOverride)` because `UseMapOverride` lives in `SafeZoneRules.Effective.cs`; E1c restores the original call (identity).
  - **E1b — Slice 2 (done).** Route: writer. Status: **Done — commit `df7bca6`** (`df7bca6a4308308d6aafe341463c7809f35a1f06`). Files: `Source/Abysmal.Security.Core/SafeZoneRules.Scope.cs` (171 lines), `SafeZoneRules.Zones.cs` (359 lines) + 12 moved pure tests in `Tests/Abysmal.Security.Tests/Program.cs` (+363 lines, 893 changed total). Reviewed via native review lineage `review-034368cc74818774` approved and acknowledged; advisory warning `R3-001` (non-blocking): several new pure helpers lacked direct test coverage (addressed in E1c).
  - **E1c — Slice 3 (done).** Route: writer. Status: **Done — commit `f7cba26`** (`f7cba2687b3553129733c72bc0fd4e927ddf6dba`). Files: `Source/Abysmal.Security.Core/SafeZoneRules.Effective.cs` (477 lines) + restored `UseMapOverride(hasMapOverride)` in `SafeZoneRules.cs` and `SafeZoneRules.Scope.cs` (matching sibling sources) + 18 new tests (+755 lines, 1238 changed total) covering the remaining Effective rules, normal-zone helper rules on moved methods, and the helper coverage flagged by `R3-001`. Reviewed via native review lineage `review-861e268638e10797` approved and acknowledged. The slice-1 line-371 note is resolved (identity restored).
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

- L3: Evidence for E0 (module/function switch core) and E1 slice 1/3 (pure safe-zone Core rules):

  - **E0 — Done.** Commit `152d24d` (`152d24dcca94fd5cb7d3e269f0ecd0e6711d1efb`) on `feat/workspace-scaffold`: `Source/Abysmal.Security.Core/ModuleSwitches.cs` (`SwitchNodeKind`, `EnableResult`, `ModuleSwitchGraph`: dependency validation, default-on, ordered disable cascade dependents-first, enable guard) + 13 pure tests in `Tests/Abysmal.Security.Tests`; test-first RED (missing namespace) -> GREEN; `pwsh -NoProfile scripts/verify.ps1` exit 0 with the three markers; native review lineage `review-044d1363df224783` approved and acknowledged.
  - **E1 — attempted as one candidate and stopped by native review.** The single candidate (4,122 changed lines) was stopped at review start by the native review provider with `lens_context_budget_exceeded` (no review authority created); the continuation is to split E1 into smaller reviewable commits. E1 is now three slices (E1a/E1b/E1c).
  - **E1a (slice 1/3) — Done.** Commit `33c0523` (`33c05230a4ac1106f952880d0d98d964c3f22a9f`) on `feat/workspace-scaffold`: `Source/Abysmal.Security.Core/SafeZoneBindings.cs` (142 lines), `SafeZoneFeatureRules.cs` (80), `SafeZoneSwitches.cs` (30), `SafeZoneRules.cs` (842) + `Tests/Abysmal.Security.Tests/Program.cs` (+913 lines, 47 tests in the runner); reviewed via native review lineage `review-151a7f2b55fbcf4c` approved and acknowledged. `SafeZoneSwitches.cs` registers the safe-zone switch nodes (module, threat detection, threat cache, triggers, response, restore) per E-S11. Slice-1 line-371 note: `SafeZoneRules.cs` line 371 inlines `hasMapOverride` instead of `UseMapOverride(hasMapOverride)` because `UseMapOverride` lives in `SafeZoneRules.Effective.cs`; E1c (slice 3) restores the original call (identity behaviour).
  - **Advisory finding (non-blocking).** `Source/Abysmal.Security.Core/SafeZoneBindings.cs:81` uses a raw `>= 0` comparison instead of a named unset-map sentinel; recorded as a later clean-up note, not blocking.
  - **E1b/E1c (slices 2-3) — pending.** Slice 2 = `SafeZoneRules.Scope.cs` + `SafeZoneRules.Zones.cs` + their pure tests; slice 3 = `SafeZoneRules.Effective.cs` + remaining pure tests (~29 deferred tests). The writer's temp holding copies were cleaned by the OS, so slices 2-3 must be re-derived from the sibling sources `D:/RimWorld_ModProjects/AbysmalOrderedWork` (`Source/AbysmalOrderedWork.Core/SafeZoneRules.Scope.cs`, `.Zones.cs`, `.Effective.cs` and the safe-zone tests in `Tests/AbysmalOrderedWork.Tests/Program.cs`) the same way slice 1 was.
  - **Peer coordination (E-S10).** The notification to peer session `01a26103` was attempted at cut start but the message was not accepted (session message rejected).
  - **Remaining tasks after E1:** E2 runtime/persistence (clean break; key-change approval gate), E3 UI + ModSettings, E4 localization, E5 strip from Abysmal Ordered Work (key-change approval), E6 optional integration (none approved), E7 verify/evidence.

- L3 note: E0 and E1 slice 1 are committed on `feat/workspace-scaffold`; E1 was split into three slices after the native review provider stopped review start with `lens_context_budget_exceeded`; E1b/E1c (slices 2-3) are next and must be re-derived from the Abysmal Ordered Work sibling sources; E2-E7 are unchanged. The `SafeZoneBindings.cs:81` raw `>= 0` comparison is a non-blocking later clean-up note. Docs-only update (test-first exception).

- L4: Evidence for E1 slices 2/3 (E1b) and 3/3 (E1c):

  - **E1b (slice 2/3) — Done.** Commit `df7bca6` (`df7bca6a4308308d6aafe341463c7809f35a1f06`) on `feat/workspace-scaffold`: `Source/Abysmal.Security.Core/SafeZoneRules.Scope.cs` (171 lines), `SafeZoneRules.Zones.cs` (359 lines) + 12 moved pure tests in `Tests/Abysmal.Security.Tests/Program.cs` (+363 lines, 893 changed total); native review lineage `review-034368cc74818774` approved and acknowledged; advisory warning `R3-001` (non-blocking): several new pure helpers lacked direct test coverage.
  - **E1c (slice 3/3) — Done.** Commit `f7cba26` (`f7cba2687b3553129733c72bc0fd4e927ddf6dba`) on `feat/workspace-scaffold`: `Source/Abysmal.Security.Core/SafeZoneRules.Effective.cs` (477 lines) + restored `UseMapOverride(hasMapOverride)` in `SafeZoneRules.cs` and `SafeZoneRules.Scope.cs` (matching sibling sources) + 18 new tests (+755 lines, 1238 changed total) covering the remaining Effective rules, normal-zone helper rules on moved methods, and the helper coverage flagged by `R3-001`; native review lineage `review-861e268638e10797` approved and acknowledged. The slice-1 line-371 note is resolved (identity restored).
  - **E1 (move pure safe-zone Core rules + tests) — COMPLETE.** All `SafeZoneRules` partial files (`SafeZoneRules.cs`, `.Effective.cs`, `.Scope.cs`, `.Zones.cs`) + `SafeZoneBindings.cs` + `SafeZoneFeatureRules.cs` + `SafeZoneSwitches.cs` are in `Abysmal.Security.Core`. Test runner total (counted from `Run(...)` lines in `Tests/Abysmal.Security.Tests/Program.cs`): 77 tests — 5 contract tests, 13 module-switch graph tests, and 59 safe-zone tests (the safe-zone group includes the 2 feature-gate tests and 3 safe-zone switch tests). `pwsh -NoProfile scripts/verify.ps1` exit 0 (0 warnings/0 errors, `All Abysmal Security tests passed.`, localization OK, `Verification passed.`).
  - **Advisory findings still open (non-blocking, later clean-up):** `R2-magic-map-sentinel` (`Source/Abysmal.Security.Core/SafeZoneBindings.cs:81` uses a raw `>= 0` comparison instead of a named unset-map sentinel).
  - **Peer coordination (E-S10):** peer session `01a26103` notification attempts were rejected (message not accepted); the owner said the Ordered Work work agent is active now.
  - **Next task:** E2 runtime/persistence with clean break (key-change approval gate only if the approach deviates from the plan or a key change arises).

- L4 note: E1b/E1c evidence recorded in Tasks and L4; E1 is complete and E2 runtime/persistence is next; non-blocking advisory `R2-magic-map-sentinel` remains open. Docs-only update (test-first exception).
