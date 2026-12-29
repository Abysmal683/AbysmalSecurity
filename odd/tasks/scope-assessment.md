# Abysmal Security — scope assessment (function ownership, existing mods, defend-zone, panel)

Status: **Scope assessment proposal awaiting owner decisions** — documentation only; no code extracted, no adapter designed, no external licence cleared.
Related: `odd/tasks/scope-discussion.md` (owner decisions 1-10, interpretation flag), `odd/tasks/workspace-scaffold.md` (S3, T11), `../AbysmalOrderedWork/odd/tasks/mod-suite-roadmap.md`, `../AbysmalOrderedWork/odd/tasks/core-extraction-evaluation.md`, `../AbysmalOrderedWork/odd/tasks/mod-suite-extraction-and-ui-plan.md`, `../AbysmalOrderedWork/odd/tasks/defend-zone-assigner.md`, `../AbysmalOrderedWork/odd/tasks/safe-zone-assigner.md`.

Paths are workspace-root relative. Note: the Ordered Work sibling folder on disk is now `../AbysmalOrderedWork` (renamed with the technical rename).

## 1. Method and owner rules

- Inputs: owner decisions 1-10 (`scope-discussion.md` §"Owner decisions"), this repo's `README.md` ideas/reference list (`README.md:134-227`), the Ordered Work planning docs above, `../AbysmalFramework/README.md` + `API.md`, `../AbysmalMedicine/README.md`, and the local mod folders inspected in §3.
- Rules binding this assessment: decision 1 (v1 = safe zones + logical threat detection and API + this evaluation of own feature / external mod / out of scope), 6 (APIs only as each module is approved), 7 (minimum first, expand/refactor; no legacy maintenance before publishing), 10 (performance and safe reading methods first), plus the owner's direct rule: evaluate existing mods to unify and strengthen, **give credits, never copy code** (clean-room, same rules as Abysmal Ordered Work).
- Classification vocabulary (from decision 1): `own feature in v1` | `own feature later` | `external mod + optional adapter` | `out of scope`.
- Items marked **[interpretation]** are the writer's reading, not owner wording; they are raised in §7.

## 2. Function-ownership evaluation (proposal)

| # | Candidate function | Proposed classification | Evidence / rationale | Credits / clean-room |
|---|---|---|---|---|
| 1 | Safe zones (lists, weighted scoring, apply/restore) | own feature in v1 (decided, decision 1) | `mod-suite-roadmap.md:10`; `core-extraction-evaluation.md:31-37` (MOVE `SafeZoneRules*.cs` to Security core; Security core must not reference Equipment/Clothes/Schedule/Focus); inventory `mod-suite-extraction-and-ui-plan.md` §2 | Own Ordered Work code; safe-zone behavior was "designed independently with no code copied" from AAAA (`safe-zone-assigner.md:18`) |
| 2 | Logical threat detection + safe-zone API | own feature in v1 (decided, decision 1) | `safe-zone-assigner.md:19` (`SafeZoneTrigger` kinds `Manual/Draft/Undraft/Threat/MapChange/Spawn/Load/Periodic`, cached per-map threat snapshots, `SafeZoneApi` Evaluate/ApplySafeZone/EffectiveKeys/RegisterRule/RegisterEvaluator/SafeZoneChanged); `../AbysmalOrderedWork/Source/Services/SafeZoneApi.cs:48`; threat gating `safe-zone-assigner.md:58-59,:75` | Own code |
| 3 | Safe-zone triggers/response config (trigger wiring, master switch, per-pawn override, calm/draft restore) | **[interpretation]** own feature in v1 only if decision 1 "deteccion logica y api" includes it; otherwise own feature later | `scope-discussion.md` §1 lists those as candidate functions to classify; behavior evidence `safe-zone-assigner.md:37-38,:45,:89,:94,:101` | Own code; same module as rows 1-2 — excluding it would ship safe zones with no trigger behavior |
| 4 | Defend-zone assigner | own feature later (recommendation; owner decision 4) — see §4 | `defend-zone-assigner.md:3-6,:9-11,:13-22` (future, T2 gated on Round 39 safe-zone layering + user approval); `core-extraction-evaluation.md:35` (future defend pure rules in Security core) | Own idea ("inverse counterpart of the safe zones"); T1 still owes an evaluation of allied-mech/combat-pawn APIs |
| 5 | Evacuation profiles / allowed-area automation on threat | external mod + optional adapter (ideas only, not v1) | `README.md:146,:174` (idea); AAAA already does exactly this (`D:/SteamLibrary/steamapps/workshop/content/294100/3264193512/About/About.xml` `<description>`: switches to `<current>#safe` area on threat, restores after) | AAAA: ideas only — no licence file, description states "Redistribution of this MOD data is prohibited.", compiled-only (no source); credit seeki / AAAA by name, implement from scratch |
| 6 | Alerts | out of scope for v1 (later candidate; external mod exists) | decision 1 (`scope-discussion.md` "Owner decisions" 1: do not promote alerts/combat/guard into v1 now); `mod-suite-extraction-and-ui-plan.md:13`; idea `README.md:172` | MoreAlerts (2324527518) credit only if a taxonomy idea is reused; no code (see §3) |
| 7 | Autonomous combat response | out of scope (proposed; out of v1 by decision 1) | `README.md:152` non-goal "a full combat-AI overhaul or a parallel job system"; `mod-suite-extraction-and-ui-plan.md:13`; external overlap: S&D family + Animals S&D (§3) | S&D (Roolo 1467764609), S&D Continued (MemeGoddess), S&D Reworked, Animals S&D — ideas/credits only, never code |
| 8 | Guard/patrol | out of scope (proposed; out of v1 by decision 1) | `mod-suite-extraction-and-ui-plan.md:13`; idea `README.md:179`; external overlap Defensive Positions (§3) | Credit Defensive Positions if an idea is reused; no code |
| 9 | Emergency policies (work/schedule/outfits/areas/drugs) | external mod + optional adapter (not v1, no engine duplication) | `README.md:149,:178` ("optional BPC integration; do not duplicate its policy engine"); state owned by Abysmal Ordered Work / Better Pawn Control; integration direction `mod-suite-extraction-and-ui-plan.md:42,:60`, `mod-suite-roadmap.md:10` (optional only, never hard dependency) | BPC (1541460369) MIT per `README.md:216` (not re-verified); adapter only, no copied policy engine |
| 10 | Medicine/triage integration | out of scope for Security — owned by Abysmal Medicine (not scaffolded) | `core-extraction-evaluation.md:39-40` (CREATE Medical's own core, last); `../AbysmalMedicine/README.md` ("Status: idea and reference list. No code, not installed."); `mod-suite-roadmap.md:13` (order Work & Clothes → Security → Medical) | Credits belong to the medical mods listed in `../AbysmalMedicine/README.md`; nothing in Security v1 |

Notes: rows 1-3 are one module and extract together (phases 2-4 of `mod-suite-extraction-and-ui-plan.md` §2). Rows 5-9 stay documented ideas, not v1 scope (`README.md:134-137`, `mod-suite-extraction-and-ui-plan.md:13`); promoting any of them needs a later explicit owner decision. Overlap is recorded per row; no external mod is declared incompatible, replaced or depended on in v1.

## 3. Existing mods evaluation

| Mod (Workshop) | Local copy? | packageId / versions | Licence evidence | Overlap with Security functions | Credit / clean-room rule |
|---|---|---|---|---|---|
| AAAA — Allowed Area Automatic Adapter (3264193512) | **yes** `D:/SteamLibrary/steamapps/workshop/content/294100/3264193512` | `seekiworksmod.no17`, author seeki, 1.4-1.7 | No licence file; About description: "Redistribution of this MOD data is prohibited." | Row 5 (evacuation on threat, `name#safe` pairs, restore) | Ideas only; no source present (compiled `1.4..1.7/Assemblies/AAAA.dll`); credit name + author |
| Search and Destroy — Roolo (1467764609) | no | unknown | none found | Row 7 | Ideas/credits only (`README.md:211` notes code/icon permissions with restrictions — unverified; do not copy) |
| S&D Continued (3232242247) | **yes** `.../294100/3232242247` | `MemeGoddess.SearchAndDestroy`, author MemeGoddess, 1.0-1.7, Harmony dependency | No licence file found; `Source/` + `SearchAndDestroy.sln` present | Row 7 | Do not read/copy source until the owner decides licence handling (§7.5) |
| S&D Reworked (3812804328) | no | unknown | none found | Row 7 (current 1.7 reference per `README.md:161`) | Ideas/credits only |
| MoreAlerts (2324527518) | no | unknown | none found; `README.md:216` says no licence on repo | Row 6 | Ideas only, from scratch |
| Better Pawn Control (1541460369) | no | unknown | MIT per `README.md:216` (unverified) | Row 9 (policies + emergency switch) | Reference only; optional adapter later, no engine copy |
| Animals Search and Destroy (2716194645) | no | unknown | none found | Row 7 (animals) | Ideas/credits only |
| Achtung! | no | no Workshop id recorded (`README.md:166`) | none found | Adjacent to rows 7-8 (draft/command UX); not a Security candidate | Reference only |
| Defensive Positions | no | no Workshop id recorded (`README.md:168`) | none found | Row 8 | Ideas/credits only |
| Run and Gun / Tacticowl | no | no Workshop id recorded (`README.md:169`) | none found | Row 7 (Tacticowl bundles S&D) | Ideas/credits only |
| Avoid Friendly Fire | no | no Workshop id recorded (`README.md:170`) | none found | Targeting safety — no Security v1 function | Reference only |

Gaps: **2 of 11** mods have a local copy (AAAA, S&D Continued); **9 of 11** have no local copy; no licence text was found for any of the 11 by direct inspection (AAAA carries a redistribution-prohibition notice, not a licence; BPC's MIT is only our own README claim); **4** have no Workshop id recorded. AAAA's exact threat list and thresholds are known only from its About description (no source).

## 4. Defend-zone assigner v1 viability (recommendation for owner decision 4)

- What it is: the inverse counterpart of safe zones ("zona a defender") — instead of fleeing to the safest zone, assign high-value zones to defend for allied mechs and combat pawns that bring their own combat behaviour; evaluate value of zones (contents: home, stockpiles, food, beds, structures/wealth) reusing safe-zone area identity and scoring pieces; respect master switches, per-pawn/per-map override layering and triggers/API (`defend-zone-assigner.md:13-18`).
- Real scope and size: no code anywhere; two tasks only — T1 evaluate vanilla/mod APIs for allied-mech/combat-pawn control and zone assignment plus minimal value scoring/API hooks; T2 implement only after safe-zone layering (Round 39) lands and the user approves (`defend-zone-assigner.md:20-22`). Status: future/deferred, "not planned now" (`:4-6`), owned by Security with optional Ordered Work integration only (`:9-11`).
- Dependency on safe-zone layering: **yes** — T2 is explicit (`:22`); the layering it names (restore memory S39a + calm detonator S39b) lives in Ordered Work today and moves to Security with the extraction (`safe-zone-assigner.md:80,:85`, `mod-suite-extraction-and-ui-plan.md` §2 phases 2-4). Its pure scoring would live in Security's own core (`core-extraction-evaluation.md:35`).
- Open feasibility risk: T1's core question (can a mod assign defend zones to allied mechs and to combat pawns that override allowed areas?) is unresolved; combat-pawn direction overlaps rows 7-8 and the README non-goal `README.md:152`.
- Recommendation **[proposal]**: **later** — defer until the safe-zone extraction/migration phases land and T1 is done. Reasons: (i) v1 would otherwise depend on an open feasibility question; (ii) its substrate (safe-zone area identity/scoring/layering) only exists in Security after the extraction, so adding it in v1 couples a new module with the migration; (iii) decision 7 says minimum first, then expand; (iv) "assign defend zones to combat pawns" sits next to the out-of-v1 combat-response line unless it stays strictly zone-assignment. If the owner still wants it in v1, capping v1 to T1 (research/design only) is the low-risk form (§7.2).

## 5. Panel evaluation (owner decision 5)

- Abysmal Ordered Work today: one main tab host, `MainTabWindow_WorkControl : MainTabWindow` (`../AbysmalOrderedWork/Source/UI/MainTab/MainTabWindow_WorkControl.cs:21`), registered through a MainButtonDef (`../AbysmalOrderedWork/Defs/MainButtonDefs/WorkControl.xml:7`). Safe zones have no own tab: they live in the General settings safe-zone section, the Zone Manager dialog (`../AbysmalOrderedWork/Source/UI/Dialogs/Dialog_ZoneManager.SafeZones.cs`) and the per-pawn Details → Zone tab (`Dialog_WorkControlDetails.Zone.Safe.cs`) — evidence `safe-zone-assigner.md:94,:101`.
- Abysmal Framework today: **no tab host or tab registry**. `../AbysmalFramework/API.md` §1, §2 and §6 expose only pure helpers and UI layout/drag/scroll/name-field widgets; `../AbysmalFramework/README.md:61` lists the "Config Mod scaffold: module tab/section shell" only as an extraction candidate, and `../AbysmalFramework/README.md:153` says "Do not extract the Config Mod shell yet; wait until a second mod actually reuses the tab host". So a panel in v1 must be Security's own (a `MainButtonDef` + `MainTabWindow` or a `Window` dialog); the Framework contributes widgets, not the shell.
- Candidates:
  - **A. Security main tab** (MainButtonDef + MainTabWindow holding safe-zone list/config, enable switch, status): pros — visible, mirrors the Ordered Work pattern (`WorkControl.xml:7`), room for later Security modules; cons — an extra button in the vanilla bar, new layout/localization to build, duplicates settings already reachable elsewhere, and a tab shell the Framework does not host yet.
  - **B. Extracted safe-zone dialog + ModSettings entry**: reuse `Dialog_ZoneManager` safe-zone section (+ `Dialog_SafeZoneCandidatePicker`, `Dialog_SafeZoneScopePicker`) that extract with the module (`mod-suite-extraction-and-ui-plan.md` §2 Inventory "UI safe-zone dialogs/columns"), opened from a Security ModSettings button and/or a small entry point: pros — least new UI, smallest diff, already part of the extraction, no new tab shell, no dependency; cons — no persistent Security surface, discoverability depends on a button, its normal-zone parts must be stripped (phase 4).
  - **C. Settings-only** (ModSettings safe-zone section, no dialog): pros — absolute minimum (decision 7); cons — weak for a list of up to 5 zones per pawn, no home for future Security modules.
- Recommendation **[proposal]**: **B for v1** (extracted safe-zone dialog + Security ModSettings entry), and revisit **A** only when a second Security module is approved; never call Abysmal Ordered Work UI and never require a Framework tab shell (`odd/tasks/workspace-scaffold.md` S10).

## 6. Replace vs adapters (owner decision 9) — deferred

- Owner position: "depende. no puedo responderlo sin observar todo el alcanze." (`scope-discussion.md` "Owner decisions" 9) — he cannot answer until the full scope is visible.
- Input this assessment contributes to that later decision: the classification table in §2 (which function is ours / external / out of scope) and the existing-mods table in §3 (licence and clean-room status).
- Still missing before the owner can decide: licence status and behavior of the 9 mods without a local copy (§3 gaps), §7.4/§7.5 answers, and a runtime check of the extracted safe-zone module. No adapter is designed now (decision 6); the only recorded direction is optional Security → `AbysmalOrderedWork.Services.EquipmentEmergencyApi` (`mod-suite-extraction-and-ui-plan.md:42,:60`), to be considered only when the relevant module is approved.

## 7. Open questions for the owner

1. **Interpretation of decision 1 "deteccion logica y api"** — which is v1: (a) safe-zone detection + trigger/response config + API, i.e. everything the extracted module already does (recommended — it is the behavior of the module and rows 1-3 are one module); (b) a narrower core: detection + API only, trigger/response config deferred; (c) another split the owner specifies.
2. **Defend-zone assigner in v1 (decision 4)**: (a) later, after the safe-zone extraction/migration (recommended, §4); (b) v1 includes T1 research/design only; (c) v1 includes implementation.
3. **First Security panel (decision 5)**: (a) extracted safe-zone dialog + ModSettings entry (recommended, option B, §5); (b) own Security main tab with safe zones + config (option A); (c) settings-only (option C).
4. **Adapters for external mods before v1 ships**: (a) none — design adapters only after that module is approved and v1 ships (recommended, decision 6); (b) design one optional adapter now for a mod the owner names.
5. **The 9 mods without a local copy (§3)**: (a) the owner points to local copies; (b) the owner allows web research of their Workshop pages/repositories; (c) leave them as-is (no inspection, credits only). Also: is the local S&D Continued copy (`.../workshop/content/294100/3232242247`, source present, no licence file) open for read-only inspection, or off-limits until a licence is confirmed?
6. **Credits format**: (a) in-game credits/notice section; (b) README credits section; (c) both (e.g. README list + in-game note). And scope: credit all 11 evaluated mods, or only mods whose ideas are actually reused?

## 8. Evidence gaps

- 9 of 11 evaluated mods have no local copy; licence evidence exists for none of the 11 by direct inspection; 4 have no Workshop id recorded (`README.md:166-170`). Nothing was looked up on the web or in `C:/Users/navar/Downloads` by this writer.
- The sibling Ordered Work docs themselves still spell pre-rename `OrderedWork.*` identifiers in `core-extraction-evaluation.md`, `emergency-equipment-intent-api.md` and `safe-zone-assigner.md` (`scope-discussion.md` §8).
- Abysmal Framework has no tab shell/registry (`../AbysmalFramework/API.md`, `README.md:61,:153`), so no panel design can assume one.
- Abysmal Medicine is a README-only idea/reference list ("No code, not installed", no packageId, no licence file); `../AbysmalEquipment` is an empty folder — there is nothing to integrate with yet for row 10.
- AAAA ships compiled only, so its threat taxonomy/thresholds are only known from its About description.
- Safe-zone in-game behavior (threat snapshots, draft skip, restore) is not yet runtime-validated (`safe-zone-assigner.md` §status notes); the decision-10 performance claim is design-level only so far.
