# Abysmal Security — scope discussion and assessment

Status: Scope decisions recorded; the scope assessment is decided in `odd/tasks/scope-assessment.md` (the owner answered its six questions and the web licence research is done; docs only, no code).

**Ordered Work rename applied (peer FYI):** the owner chose a full technical rename of Ordered Work. Final identifiers on sibling `main` (`dabbc087`, `8939d74c`, `3e865a6b`, plus docs commit `f584cc42`): display name **Abysmal Ordered Work**; packageId `Abysmal683.AbysmalOrderedWork`; assemblies `AbysmalOrderedWork.dll` / `AbysmalOrderedWork.Core.dll`; namespace root `AbysmalOrderedWork`; optional emergency intent API full name `AbysmalOrderedWork.Services.EquipmentEmergencyApi`; Config folder `Config/AbysmalOrderedWork`; install folder `AbysmalOrderedWork`. The sibling workspace folder on disk is now `../AbysmalOrderedWork` (renamed with the technical rename), so the relative doc paths below point at `../../AbysmalOrderedWork/...`. **Security identity stays Abysmal Security / packageId `Abysmal683.AbysmalSecurity`** per the owner's explicit choice in this workspace (committed as `b1b6619`); the peer rename message said "Abysmal683.Security unchanged", which was already outdated — that packageId is not reverted. No hard dependency is added.

Related: `odd/tasks/workspace-scaffold.md` (S1, S3, S8, S9, S10), `../../AbysmalOrderedWork/odd/tasks/mod-suite-roadmap.md`, `../../AbysmalOrderedWork/odd/tasks/core-extraction-evaluation.md`, `../../AbysmalOrderedWork/odd/tasks/mod-suite-extraction-and-ui-plan.md`, `../../AbysmalOrderedWork/odd/tasks/defend-zone-assigner.md`, `../../AbysmalOrderedWork/odd/tasks/emergency-equipment-intent-api.md`.

## Owner decisions (recorded)

Owner answered the 10 scope questions (peer message relayed verbatim in `odd/tasks/workspace-scaffold.md` L8). From now on Security owns remaining scope questions directly with the owner (ask the owner directly; notify session `01a26103` only when the safe-zone extraction cut starts or a key change needs owner approval before continuing).

1. **v1 boundary:** v1 = safe zones + logical threat detection and API + an evaluation of which functions integrate as own features / external mods / out of scope. Do not promote alerts/combat/guard into v1 now; include that evaluation in the scope assessment. ("safe zones + deteccion logica y api, + una evaluacion de que funcionens se integraran propia/mods externos/ no abarca.")
2. **Save migration:** clean break. ("corte limpio")
3. **Extraction phase order:** accepted as proposed; but if there are key changes, the adjustment must be approved before continuing. ("esta bien, pero si ahi cambios claves, esta aprobado el ajuste antes de seguir.")
4. **Defend-zone assigner:** consider adding it to v1 if it is still a good idea after the scope evaluation. ("considero agregarlo a la v1, si es que aun es buena idea en la evaluacion de alcanze.")
5. **UI/tab shell:** first evaluate which panel it should be; yes a Security's own panel first, then later evaluate which panels can be unified without forcing dependencies. ("primero ahi que evaluar cual seria el panel. pero si seria uno propio y luego ver cuales pueden unificarse sin forzar dependencias.")
6. **Optional EquipmentEmergencyApi adapters/APIs:** APIs should emerge only as each module is approved, so experimental things do not become legacy API. ("las api deben surgir a medida que ya se aprueba un modulo, asi si algo esta en experimental, evitamos api legacy.")
7. **First vertical slice / development approach:** choose the minimum and expand/refactor, with the hard rule of not maintaining legacy until after publishing. ("optaremos por lo minimo y se ira expandiendo y refactorizando, con la regla dura de no mantener legacy hasta despues de publicar.")
8. **Autonomy levels:** defer to the user; an explicit control and off button is useful to avoid uncomfortable cases. ("difiere al usuario, un control y boton apagado es util para evitar casos incomodos.")
9. **Replace vs adapters and compatibility targets:** depends; cannot answer without observing the full scope. Defer until the scope evaluation. ("depende. no puedo responderlo sin observar todo el alcanze.")
10. **Vanilla substrate/relations/performance:** always prioritize performance and safe reading methods. ("siempre priorizando el rendimiento y metodos seguro de lectura.")

**Interpretation flag (confirmed by the owner):** "deteccion logica y api" was read here as logical threat detection and API (the existing safe-zone threat gating plus the safe-zone API surface). The owner confirmed it means **the whole safe-zone module including trigger/response config** (safe zones + logical detection + trigger/response config + API; Spanish selected label `"Todo el módulo (recomendado)"`, `odd/tasks/scope-assessment.md` "Owner decisions on this assessment"). The wording `"deteccion logica y api"` is the owner's own quote; the confirmation is the owner's answer 1 of the assessment questions.

## 1. v1 boundary (decided)

Per owner decision 1: v1 of Abysmal Security = **safe zones + logical threat detection and API + the function-ownership evaluation** (own feature / external mod / out of scope). The evaluation is part of the scope assessment, not gameplay scope.

- **Safe zones:** `SafeZoneRules*.cs` pure core and `SafeZoneService*`/`SafeZoneApi`/`SafeZoneStore` runtime, plus its UI/localization/tests carried with the extraction (`mod-suite-extraction-and-ui-plan.md` §2 Inventory).
- **Logical threat detection and API:** the existing safe-zone threat gating (active/visible threats) and the safe-zone API surface are the v1 starting point; trigger kinds (`Manual`/`Draft`/`Undraft`/`Threat`/`MapChange`/`Spawn`/`Load`/`Periodic`/`Calm`), per-save config, per-pawn overrides and calm/draft restore (`safe-zone-assigner.md` Rounds 28-50) are **in v1** per the owner's answer 1 (the whole safe-zone module; classification in `odd/tasks/scope-assessment.md` §2 rows 1-3).
- **Stays in Abysmal Ordered Work:** normal zone assignment and hunting (`mod-suite-roadmap.md` L11; `core-extraction-evaluation.md` §"KEEP in Work & Clothes internal Core"). Abysmal Ordered Work keeps optional integration only, never a hard dependency (`mod-suite-roadmap.md` L10).
- **Defend-zone assigner:** owned by Security (`defend-zone-assigner.md` §Suite decision and §Status, currently "future", T2 gated on layering + user approval); considered for v1 only if it is still a good idea after the scope evaluation (owner decision 4); **decided later** by the owner's answer 2 (see `odd/tasks/scope-assessment.md` §4).

## 2. Explicitly OUT of v1

Alerts, autonomous combat response and guard/patrol stay **out of v1** now; promoting any of them needs a later explicit owner decision. The owner asked that the scope assessment include the own-feature / external-mod / out-of-scope evaluation for them and the other candidate functions (done in `odd/tasks/scope-assessment.md` §2).

- `mod-suite-extraction-and-ui-plan.md` §1: "Not committed v1 scope: SecuritySuite README items for alerts, combat response, and guard-patrol are candidate ideas only; they require explicit owner scope confirmation."
- `mod-suite-roadmap.md` L10 enumerates Security ownership as safe zones, threat evaluation, triggers and response plus the defend-zone assigner; alerts/combat response/guard-patrol are not listed.
- Rationale kept: they expand the mod into an alert board, autonomous combat AI and patrol assignment (README non-goal: "a full combat-AI overhaul or a parallel job system").

## 3. Save migration: clean break (decided)

Owner decision 2 chose **Option A clean break**: existing Ordered Work safe-zone config (global default list, per-map overrides, per-pawn per-map lists/overrides, restore memories) is not converted; Security starts with new defaults (`[Home]` default list, enabled Off per `safe-zone-assigner.md` Round 48) and Ordered Work stops reading its safe-zone save fields. Accepted pre-publication because clean boundary changes are allowed before Steam publication, while post-publication `packageId`, defNames and save-facing types must be preserved (`mod-suite-roadmap.md` L13). Consequence: players/tests lose configured safe-zone lists on first Security save; the bridge/migration work (the "moderate" extraction item per `core-extraction-evaluation.md` §Extraction feasibility classification) is skipped. No bridge is designed; any future migration would need a new owner decision.

## 4. Ordered Work extraction source and phase list

Owner decision 3 accepted the phase order below as proposed, **with the condition that any key change must be approved by the owner before continuing**.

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
6. Optional integration: call `AbysmalOrderedWork.Services.EquipmentEmergencyApi.RequestEmergencyIntent(pawn, "Abysmal683.AbysmalSecurity")` when Abysmal Ordered Work is present (no hard dependency). Phase 6 is hypothetical until a Security module is approved for it (owner decision 6, §5).
7. Verify both mods standalone and together.

Suite order: Work & Clothes → Security → Medical, standalone-first, no duplicate DLLs (`mod-suite-roadmap.md` L13; `core-extraction-evaluation.md` §Recommendation). Defend-zone assigner work comes "only after safe-zone layering (Round 39) lands and the user approves" (`defend-zone-assigner.md` §Tasks) and after the scope evaluation (owner decision 4).

## 5. Optional EquipmentEmergencyApi integration

Per owner decision 6, APIs emerge only as each module is approved, so experimental work does not become legacy API. The adapter is **not designed now**; it is considered only when the relevant Security module is approved. When that happens, Security may call Abysmal Ordered Work's public emergency intent API (`AbysmalOrderedWork.Services.EquipmentEmergencyApi`, assembly `AbysmalOrderedWork.dll`) only when Abysmal Ordered Work is loaded (optional/soft adapter, e.g. reflection or guarded reference); Abysmal Ordered Work must never reference Security (`mod-suite-extraction-and-ui-plan.md` §3; `mod-suite-roadmap.md` L10) and no hard dependency is added.

Limits to respect (`emergency-equipment-intent-api.md` §Constraints, §Runtime validation): runtime/session state only, not persisted (Security must reapply intent after load/new game); multiple source tokens are independent; invalid pawn/source is a no-op; external-caller auto-dress is still unverified (§Status).

Source token note: the token is caller-defined (`emergency-equipment-intent-api.md` §Specs S2 / §Constraints). The confirmed Security packageId is `Abysmal683.AbysmalSecurity` (owner decision in `workspace-scaffold.md` L5, committed `b1b6619`), so a future adapter would pass `"Abysmal683.AbysmalSecurity"` (or any stable token). The `"Abysmal683.Security"` spelling quoted from Ordered Work docs above is kept verbatim and is not Security's packageId.

## 6. Shared UI/tab shell direction (Abysmal Framework)

Document only, not implemented; no mod-to-mod hard UI calls (`odd/tasks/workspace-scaffold.md` S10). Per owner decision 5: **Security's own panel first**, but first evaluate which panel it should be (decided: option B, extracted safe-zone dialog + Security ModSettings entry — owner answer 3, `odd/tasks/scope-assessment.md` §5); later evaluate which panels can be unified without forcing dependencies.

- This is a **direction, not an existing Framework capability**: neither `../AbysmalFramework/AGENTS.md` nor `../AbysmalFramework/API.md` describes a tab shell or tab registry. `../AbysmalFramework/README.md` §3.1 lists "Config Mod scaffold: module tab/section shell and settings-row conventions" only as an extraction candidate, and §7.1 item 3 says: "Do not extract the Config Mod shell yet; wait until a second mod actually reuses the tab host (the host is tied to OrderedWork module switches)."
- Recorded options (`mod-suite-extraction-and-ui-plan.md` §3): A shared UI shell/tab registry in Abysmal Framework (recommended long-term; needs Framework Slice 3/shell work; mods register tabs, Framework host calls providers; standalone fallback when one mod is loaded), B host extension API in Abysmal Ordered Work, C independent panels per mod. Caller order: Framework host loads → mods register → host invokes tab callbacks → mod-to-mod only through optional public API/adapters.
- Decision: build Security's own panel first; adopt a Framework tab shell or unify panels only after the owner approves and Framework provides the host; never force cross-mod dependencies.

## 7. Remaining scope assessment (six questions answered)

Owner answers 1-10 are recorded above. Question status: Q1 answered (decision 1: v1 boundary; out-of-v1 stays out, evaluation included), Q2 answered (decision 2: clean break), Q3 answered (decision 3: phase order accepted with key-change approval), Q4 answered as conditional (decision 4: evaluate first, then consider for v1), Q5 answered (decision 5: own panel first, evaluate panel then unification without forcing dependencies), Q6 answered (decision 6: APIs per approved module; no adapter design now), Q7 answered (decision 7: minimum then expand/refactor; no legacy maintenance before publishing), Q8 deferred (decision 8: defer to the user; explicit control and off button), Q9 deferred (decision 9: until the full scope evaluation is done), Q10 answered (decision 10: performance first, safe reading methods).

Decided development rules: minimum first then expand/refactor; hard rule of no legacy maintenance until after publishing; performance always first with safe reading methods; autonomy deferred to the user with an explicit control and off button; credits for ideas with clean-room implementations (never copy code).

Concrete assessment work — deliverable: **`odd/tasks/scope-assessment.md`** (all six open questions answered by the owner, web licence research done; covers points a-e below):

- **a. Function-ownership evaluation** → `odd/tasks/scope-assessment.md` §2: for each candidate function — safe zones, threat detection/API, defend-zone assigner, alerts, combat response, guard/patrol, emergency policies, evacuation profiles — classify as own feature / integration with an external mod / out of scope, with credits and clean-room constraints (owner rule: give credits, never copy code).
- **b. Defend-zone assigner v1 viability** → `odd/tasks/scope-assessment.md` §4: after (a), decide whether it is still a good idea to include in v1 (decision 4) versus later.
- **c. First panel** → `odd/tasks/scope-assessment.md` §5: which panel Security should have first (safe-zone manager, threat board, profiles, overlays, etc.) and which panels could later unify without forcing dependencies (decision 5).
- **d. Replace-vs-adapters and compatibility targets** → `odd/tasks/scope-assessment.md` §6: owner deferred until the full scope is visible (decision 9); evaluate after (a) and (e).
- **e. Existing-mods evaluation** → `odd/tasks/scope-assessment.md` §3, the one the owner asked for: AAAA, Search and Destroy variants, MoreAlerts, Better Pawn Control, Achtung!, Defensive Positions, Run and Gun/Tacticowl, Animals S&D, Avoid Friendly Fire — purpose, license status, overlap with v1/candidates, credit/clean-room rule.

The six open questions raised by the assessment were answered by the owner and recorded in `odd/tasks/scope-assessment.md` ("Owner decisions on this assessment"; also `odd/tasks/workspace-scaffold.md` T12/L11); its §7 now lists the remaining work after the decisions.

## 8. Evidence gaps (not stated in the referenced docs)

- Localization key files/names and test file/names for the safe-zone extraction: not itemized in `mod-suite-extraction-and-ui-plan.md` §2 (only "~75 localization keys, ~50 tests").
- Abysmal Framework tab shell/registry: not described in `AGENTS.md` or `API.md`; only a candidate in `README.md` §3.1 and explicitly deferred in §7.1.
- External-caller auto-dress via `AbysmalOrderedWork.Services.EquipmentEmergencyApi`: still listed as unverified in `emergency-equipment-intent-api.md` §Status/§Runtime validation; re-checked after the rename and the doc states nothing new about the rename, the new namespace or external-caller auto-dress.
- Source token spelling: the quoted Ordered Work plan evidence uses `"Abysmal683.Security"`; the token is caller-defined, not a packageId, and the confirmed Security packageId is `Abysmal683.AbysmalSecurity` (see §5 note).
- Rename coverage in the cited Ordered Work docs is partial: `mod-suite-roadmap.md` and `mod-suite-extraction-and-ui-plan.md` were updated to "Abysmal Ordered Work" / `Source/AbysmalOrderedWork.Core` (`8939d74c`), but `core-extraction-evaluation.md`, `emergency-equipment-intent-api.md` and `safe-zone-assigner.md` still spell pre-rename `Source/OrderedWork.Core`, `OrderedWork.Services`, `OrderedWork.dll`, `Config/OrderedWork` and `Tests/OrderedWork.Tests`; the plan §1 identity also still says `packageId Abysmal683.Security` and `SecuritySuite`, which the owner already superseded (`Abysmal683.AbysmalSecurity`, folder `AbysmalSecurity`).
- Function-ownership classification, licenses of the listed external mods, and the first panel choice: decided in `odd/tasks/scope-assessment.md` (§2, §3, §5) by the owner's seven answers; web licence research done for the 9 mods without a local copy; remaining licence unknowns (no licence stated for the S&D family, Animals S&D, MoreAlerts, Better Pawn Control, Run and Gun/TacticOwl; 4 mods without a Workshop id) are listed in `odd/tasks/scope-assessment.md` §3, §8.
