# Abysmal Security — expected-scope discussion proposal

Status: Proposal awaiting owner decisions — documentation only; no code written and no Ordered Work code extracted or copied.

**Ordered Work rename applied (peer FYI):** the owner chose a full technical rename of Ordered Work. Final identifiers on sibling `main` (`dabbc087`, `8939d74c`, `3e865a6b`, plus docs commit `f584cc42`): display name **Abysmal Ordered Work**; packageId `Abysmal683.AbysmalOrderedWork`; assemblies `AbysmalOrderedWork.dll` / `AbysmalOrderedWork.Core.dll`; namespace root `AbysmalOrderedWork`; optional emergency intent API full name `AbysmalOrderedWork.Services.EquipmentEmergencyApi`; Config folder `Config/AbysmalOrderedWork`; install folder `AbysmalOrderedWork`. The sibling workspace folder on disk is still `../OrderedWork`, so the relative doc paths below are unchanged. **Security identity stays Abysmal Security / packageId `Abysmal683.AbysmalSecurity`** per the owner's explicit choice in this workspace (committed as `b1b6619`); the peer rename message said "Abysmal683.Security unchanged", which was already outdated — that packageId is not reverted. No hard dependency is added.

Related: `odd/tasks/workspace-scaffold.md` (S1, S3, S8, S9, S10), `../../OrderedWork/odd/tasks/mod-suite-roadmap.md`, `../../OrderedWork/odd/tasks/core-extraction-evaluation.md`, `../../OrderedWork/odd/tasks/mod-suite-extraction-and-ui-plan.md`, `../../OrderedWork/odd/tasks/defend-zone-assigner.md`, `../../OrderedWork/odd/tasks/emergency-equipment-intent-api.md`.

## 1. v1 boundary (proposal)

Proposal (from S3 and `OrderedWork/odd/tasks/mod-suite-roadmap.md` §Suite decisions, L10-L11): v1 of Abysmal Security = **safe zones, threat evaluation, triggers and response migrated from Abysmal Ordered Work**, plus the defend-zone assigner if the owner confirms it for v1 (see §4 and Q4). The first three are confirmed scope decisions in the Ordered Work docs:

- Safe zones: `SafeZoneRules*.cs` pure core and `SafeZoneService*`/`SafeZoneApi`/`SafeZoneStore` runtime, plus its UI/localization/tests carried with the extraction (`mod-suite-extraction-and-ui-plan.md` §2 Inventory).
- Threat evaluation, triggers, response: the existing safe-zone threat gating (active/visible threats), trigger kinds (`Manual`/`Draft`/`Undraft`/`Threat`/`MapChange`/`Spawn`/`Load`/`Periodic`/`Calm`), layered per-save config, per-pawn overrides and calm/draft restore (`OrderedWork/odd/tasks/safe-zone-assigner.md` Rounds 28-50).
- **Stays in Abysmal Ordered Work:** normal zone assignment and hunting (`mod-suite-roadmap.md` L11; `core-extraction-evaluation.md` §"KEEP in Work & Clothes internal Core"). Abysmal Ordered Work keeps optional integration only, never a hard dependency (`mod-suite-roadmap.md` L10).
- **Defend-zone assigner:** owned by Security per `defend-zone-assigner.md` §Suite decision and §Status, but described there as "future" and its T2 says "Implement only after safe-zone layering lands and the user approves" (`defend-zone-assigner.md` §Tasks). The v1 question is therefore open (Q4).

## 2. Explicitly OUT of v1

Alerts, autonomous combat response and guard/patrol are **out of v1**:

- `mod-suite-extraction-and-ui-plan.md` §1: "Not committed v1 scope: SecuritySuite README items for alerts, combat response, and guard-patrol are candidate ideas only; they require explicit owner scope confirmation."
- `mod-suite-roadmap.md` L10 enumerates Security ownership as safe zones, threat evaluation, triggers and response plus the defend-zone assigner; alerts/combat response/guard-patrol are not listed.
- The README sections "Ideas and open questions (not committed v1 scope)" keep them as ideas/open questions only (`README.md`).

Rationale: they expand the mod into an alert board, autonomous combat AI and patrol assignment (a full combat-AI overhaul is an explicit README non-goal: "Non-goal: a full combat-AI overhaul or a parallel job system"). Entering any later version requires an explicit owner decision (Q1).

## 3. Save migration: clean break vs bridge

Owner decision; the referenced docs do not recommend either option ("Clean save break vs migration bridge" is listed as an open decision in `mod-suite-extraction-and-ui-plan.md` §2 Open decisions and §1 open question 2, and in §6 item 3).

| Option | What it means for an existing Ordered Work save | Consequences | Effort |
|---|---|---|---|
| **A. Clean break** | Safe-zone config (global default list, per-map overrides, per-pawn per-map lists/overrides, restore memories) is not converted; Security starts with new defaults (`[Home]` default list, enabled Off per `safe-zone-assigner.md` Round 48). Ordered Work stops reading its safe-zone save fields. | Simplest; acceptable pre-publication because "Clean boundary changes are allowed before Steam publication. After publication, preserve `packageId`, defNames and save-facing types" (`mod-suite-roadmap.md` L13). Players/tests lose configured safe-zone lists on first Security save. | Low-ish: extraction plan calls moving rules "moderate" because "Security save data/fields must be migrated later" (`core-extraction-evaluation.md` §Extraction feasibility classification / §Recommendation) — that migration work is skipped with a clean break. |
| **B. Bridge** | A migration reader/writer maps existing Ordered Work scribed safe-zone fields and `safe-zones.json` into Security's own save data/config at load or first run. | Preserves existing configurations across the mod split; adds cross-mod save compatibility code and testing. | Higher; Ordered Work itself already dropped legacy zone/safe-zone save support in Round 48 (breaking) (`safe-zone-assigner.md` Round 48), so the bridge must target the current schema only. |

No recommendation is made here because the docs support neither option explicitly; they only note that Ordered Work is not yet uploaded and that "avoid uploading with safe zones if the owner wants them out. Extraction is large and not an incidental patch" (`mod-suite-extraction-and-ui-plan.md` §2 Open decisions).

## 4. Ordered Work extraction source and phase list

Source list from the referenced Ordered Work docs (exact counts reported, "verify exact counts at extraction time", `mod-suite-extraction-and-ui-plan.md` §2). Paths below are the post-rename layout on sibling `main`; the rename also changed the assembly (`AbysmalOrderedWork.dll`, Core `AbysmalOrderedWork.Core.dll`), the namespace root (`AbysmalOrderedWork`, i.e. `AbysmalOrderedWork.Core` / `AbysmalOrderedWork.Services` / `AbysmalOrderedWork.Config` / `AbysmalOrderedWork.UI`) and the packageId (`Abysmal683.AbysmalOrderedWork`).

- **Own Core (pure rules):** `Source/AbysmalOrderedWork.Core/SafeZoneRules.cs`, `SafeZoneRules.Effective.cs`, `SafeZoneRules.Scope.cs`, `SafeZoneRules.Zones.cs`; Security-specific pieces of `ZoneFeatureRules.cs` and safe-zone gates; future defend-zone/threat/response pure rules (`core-extraction-evaluation.md` §"MOVE to Security's own core"). `ZonePolicyRules.cs` and normal-zone integration stay in Abysmal Ordered Work (`core-extraction-evaluation.md` §"KEEP in Work & Clothes internal Core").
- **Runtime/persistence:** `SafeZoneService*.cs` (~2.6k lines), `SafeZoneApi`, `SafeZoneStore` (~675 lines), shared `ZoneAssignmentService` parts (`mod-suite-extraction-and-ui-plan.md` §2 Inventory). Observed at `Source/Services/SafeZoneService.cs` (plus `.Lifecycle.cs`, `.Resolution.cs`), `Source/Services/SafeZoneApi.cs`, `Source/Config/SafeZoneStore.cs`, `Source/Services/ZoneAssignmentService*.cs` (namespaces `AbysmalOrderedWork.Services` / `AbysmalOrderedWork.Config`).
- **UI:** "UI safe-zone dialogs/columns" (`mod-suite-extraction-and-ui-plan.md` §2 Inventory); observed candidates: `Source/UI/Dialogs/Dialog_ZoneManager.cs` (+ `.List`/`.SafeZones`/`.MapActions`), `Dialog_WorkControlDetails.Zone.cs` (+ `.Normal`/`.Safe`/`.Clipboard`), `Dialog_SafeZoneCandidatePicker.cs`, `Dialog_SafeZoneScopePicker.cs`, `Dialog_ZonePicker.cs` (namespace `AbysmalOrderedWork.UI`); normal-zone parts stay in Abysmal Ordered Work.
- **Localization:** ~75 keys (`mod-suite-extraction-and-ui-plan.md` §2 Inventory; exact files/key names are not stated in the referenced docs).
- **Tests:** ~50 tests (`mod-suite-extraction-and-ui-plan.md` §2 Inventory; specific test file/names are not itemized there; the suite lives in `Tests/AbysmalOrderedWork.Tests/Program.cs`).

Note on the cited docs after the rename: `mod-suite-roadmap.md` and `mod-suite-extraction-and-ui-plan.md` were updated by the rename commit (`8939d74c`) to say "Abysmal Ordered Work" and `Source/AbysmalOrderedWork.Core`, while `core-extraction-evaluation.md`, `emergency-equipment-intent-api.md` and `safe-zone-assigner.md` still spell the pre-rename `Source/OrderedWork.Core`, `OrderedWork.Services`, `OrderedWork.dll`, `Config/OrderedWork` and `Tests/OrderedWork.Tests`; the paths above are the actual current layout on `main`.

Phases/order per `mod-suite-extraction-and-ui-plan.md` §2 Phases:

1. Scaffold Security mod (identity, Framework dependency, own Core layout) — done in this workspace (`bfbef4a`, `e78f4f6`).
2. Move pure Core rules and their tests.
3. Move runtime/persistence to Security's own save, config and cleanup.
4. Move UI/settings; strip Abysmal Ordered Work safe-zone fields, keys, tests and docs.
5. Adjust policy schema, cleanup and global snapshot in Abysmal Ordered Work.
6. Optional integration: call `AbysmalOrderedWork.Services.EquipmentEmergencyApi.RequestEmergencyIntent(pawn, "Abysmal683.AbysmalSecurity")` when Abysmal Ordered Work is present (no hard dependency).
7. Verify both mods standalone and together.

Suite order: Work & Clothes → Security → Medical, standalone-first, no duplicate DLLs (`mod-suite-roadmap.md` L13; `core-extraction-evaluation.md` §Recommendation). Defend-zone assigner work comes "only after safe-zone layering (Round 39) lands and the user approves" (`defend-zone-assigner.md` §Tasks).

## 5. Optional integration via Abysmal Ordered Work EquipmentEmergencyApi

Proposal: Security may call Abysmal Ordered Work's public emergency intent API later, **only when Abysmal Ordered Work is loaded** (optional/soft adapter, e.g. reflection or guarded reference); Abysmal Ordered Work must never reference Security (`mod-suite-extraction-and-ui-plan.md` §3; `mod-suite-roadmap.md` L10) and no hard dependency is added. The owner prompt's `OrderedWorkEquipmentEmergencyApi` (pre-rename shorthand) corresponds to the implemented type `AbysmalOrderedWork.Services.EquipmentEmergencyApi` (namespace `AbysmalOrderedWork.Services`, assembly `AbysmalOrderedWork.dll`; its own doc `emergency-equipment-intent-api.md` §Implementation T1 and §Constraints still spell it pre-rename as `OrderedWork.Services.EquipmentEmergencyApi` / `OrderedWork.dll`). The plan §2 Phase 6 still spells the call `EquipmentEmergencyApi.RequestEmergencyIntent(pawn, "Abysmal683.Security")` — quoted doc evidence; the caller token is caller-defined, see the note at the end of this section.

What it does (`emergency-equipment-intent-api.md` §Status, §Specs S2, §Implementation):

- Signals external emergency intent per pawn keyed by caller source token so Emergency ("draft") equipment sets activate without vanilla draft; effective Emergency active = `Pawn.Drafted` OR external intent (`EquipmentEmergencyRules.IsEmergencyActive`).
- Existing autonomy/pre-work planning then dresses the pawn through the existing 180-tick autonomy path; clearing intent returns to normal planning. No per-frame scanning.
- Public surface: `IsEmergencyActive`, `HasEmergencyIntent`, `SetEmergencyIntent`, `RequestEmergencyIntent` (reference-counted, returns disposable subscription), `ClearEmergencyIntent`, `ClearAllEmergencyIntents`, `EmergencyChanged`.

Limits to respect (`emergency-equipment-intent-api.md` §Constraints, §Runtime validation):

- Runtime/session state only: **not persisted** (no Scribe field, no UI/localization), so Security must reapply intent after load/new game.
- Multiple source tokens are independent; invalid pawn/source is a no-op; caller needs no hard dependency beyond referencing `AbysmalOrderedWork.dll` (optional/reflection-friendly).
- External-caller auto-dress is still unverified: the Runtime validation checklist is open and the status says "External-caller auto-dress remains to verify when the future Security mod consumes the API" (`emergency-equipment-intent-api.md` §Status).

Owner decision: whether this adapter is part of the first Security slice or a later version (Q6).

Note on the source token: the token is caller-defined (`emergency-equipment-intent-api.md` §Specs S2 / §Constraints: multiple source tokens are independent, and the caller passes its own stable token). The confirmed Security packageId is `Abysmal683.AbysmalSecurity` (owner decision in `workspace-scaffold.md` L5, committed `b1b6619`), so the adapter proposal would pass `"Abysmal683.AbysmalSecurity"` as the source token (or any stable token). The `"Abysmal683.Security"` spelling in the quoted Ordered Work doc evidence above is kept verbatim and is not Security's packageId.

## 6. Shared UI/tab shell direction (Abysmal Framework)

Document only, not implemented; no mod-to-mod hard UI calls (`odd/tasks/workspace-scaffold.md` S10).

- This is a **direction, not an existing Framework capability**: neither `../AbysmalFramework/AGENTS.md` nor `../AbysmalFramework/API.md` describes a tab shell or tab registry. `../AbysmalFramework/README.md` §3.1 lists "Config Mod scaffold: module tab/section shell and settings-row conventions" only as an extraction candidate, and §7.1 item 3 says: "Do not extract the Config Mod shell yet; wait until a second mod actually reuses the tab host (the host is tied to OrderedWork module switches)."
- Recorded options (`mod-suite-extraction-and-ui-plan.md` §3): A shared UI shell/tab registry in Abysmal Framework (recommended long-term; needs Framework Slice 3/shell work; mods register tabs, Framework host calls providers; standalone fallback when one mod is loaded), B host extension API in Abysmal Ordered Work, C independent panels per mod. Caller order: Framework host loads → mods register → host invokes tab callbacks → mod-to-mod only through optional public API/adapters.
- Proposal: build Security's own panel for now; adopt a Framework tab shell only after the owner approves and Framework provides the host.

## 7. Open questions for the owner

1. **Confirm v1 boundary and the out-of-v1 list** (includes README open Q1 "combat/evacuation + alerts" vs "integral map safety"): (a) v1 = S3 safe zones/threat/triggers/response only, with alerts/combat response/guard-patrol out of any version for now; (b) same v1, but keep alerts/combat response/guard-patrol as allowed later-version candidates; (c) promote one or more of them into v1 (state which).
2. **Save migration approach:** (a) clean break (Option A in §3); (b) bridge/migration (Option B in §3); (c) defer until an extraction design spike estimates effort.
3. **Confirm extraction phase order and source handoff:** (a) accept the §4 file list and the plan's phase order 1-7 (`mod-suite-extraction-and-ui-plan.md` §2 Phases); (b) accept with reordering (state the order); (c) narrow the first handoff (e.g. Core rules + tests only first).
4. **Defend-zone assigner in v1 or later:** (a) later after safe-zone migration (matches "future" wording and `defend-zone-assigner.md` T2); (b) include in v1; (c) defer until safe-zone layering lands.
5. **UI/tab shell approach** (includes README open Q5 UI form: alert board, profiles, area pairs, patrol/guard posts, overlays — only for later versions as applicable): (a) standalone Security panel now, shared Framework tab shell later on approval; (b) wait for/request Framework tab shell before Security UI; (c) host Security inside Ordered Work's panel (Option B).
6. **Optional `AbysmalOrderedWork.Services.EquipmentEmergencyApi` adapter scope:** (a) include in v1 as soft adapter only when Abysmal Ordered Work is loaded; (b) later version after Abysmal Ordered Work verifies external-caller auto-dress; (c) no adapter.
7. **First vertical slice:** (a) ordered phase 2 of the plan first (pure safe-zone Core rules + their tests migrated); (b) README's earlier proposal "threat board + evacuation profile + manual override" (note: includes alerts/evacuation profile, which are outside §2); (c) a thin end-to-end safe-zone slice (core rules + threat trigger + save/config, no UI yet).
8. **Autonomy levels** (README open Q2, only if/when automation enters scope): (a) Observe / Suggest / Semi / Auto with manual override always winning; (b) Semi + Auto only; (c) defer.
9. **Replace vs adapters and compatibility targets** (README open Q3 and Q6: AAAA, S&D, MoreAlerts, Better Pawn Control, Achtung!, Combat Extended, Tacticowl): (a) hub/adapters only, no replacements; (b) adapters plus replace AAAA/S&D/MoreAlerts where clean-room; (c) confirm target compatibility list explicitly.
10. **Vanilla substrate, relation to other mods and performance** (README open Q4, Q7, Q8): confirm (a) vanilla substrate allowed areas/alerts/lord/job/drafting/think trees with optional Abysmal Ordered Work/MedicineSuite bridges only, event-driven/no per-tick full-map scans; (b) same, but drop or add specific compatibility targets now; (c) defer until a feature needs them.

## 8. Evidence gaps (not stated in the referenced docs)

- Clean break vs bridge: no recommendation or cost estimate in any referenced Ordered Work doc (`mod-suite-extraction-and-ui-plan.md` §2 Open decisions only).
- Defend-zone assigner in v1: Ordered Work docs call it "future" and gate T2 on owner approval, but never assign it to v1 or a later Security version.
- Localization key files/names and test file/names for the safe-zone extraction: not itemized in `mod-suite-extraction-and-ui-plan.md` §2 (only "~75 localization keys, ~50 tests").
- Abysmal Framework tab shell/registry: not described in `AGENTS.md` or `API.md`; only a candidate in `README.md` §3.1 and explicitly deferred in §7.1.
- External-caller auto-dress via `AbysmalOrderedWork.Services.EquipmentEmergencyApi`: still listed as unverified in `emergency-equipment-intent-api.md` §Status/§Runtime validation; re-checked after the rename and the doc states nothing new about the rename, the new namespace or external-caller auto-dress.
- Source token spelling: the quoted Ordered Work plan evidence uses `"Abysmal683.Security"`; the token is caller-defined, not a packageId, and the confirmed Security packageId is `Abysmal683.AbysmalSecurity` (see §5 note).
- Rename coverage in the cited Ordered Work docs is partial: `mod-suite-roadmap.md` and `mod-suite-extraction-and-ui-plan.md` were updated to "Abysmal Ordered Work" / `Source/AbysmalOrderedWork.Core` (`8939d74c`), but `core-extraction-evaluation.md`, `emergency-equipment-intent-api.md` and `safe-zone-assigner.md` still spell pre-rename `Source/OrderedWork.Core`, `OrderedWork.Services`, `OrderedWork.dll`, `Config/OrderedWork` and `Tests/OrderedWork.Tests`; the plan §1 identity also still says `packageId Abysmal683.Security` and `SecuritySuite`, which the owner already superseded (`Abysmal683.AbysmalSecurity`, folder `AbysmalSecurity`).
