# Abysmal Security — scope definition proposal (prisoners, anomalies, areas, dressing, combat)

Status: Scope definition proposal (new areas) — awaiting owner decisions; documentation only, no code.
Related: `odd/tasks/workspace-scaffold.md` (S3, T14, L13), `odd/tasks/scope-assessment.md`, `odd/tasks/scope-discussion.md`, `odd/tasks/safe-zone-extraction.md`, `../../AbysmalOrderedWork/odd/tasks/defend-zone-assigner.md`, `README.md`.

## Mod objective

Improve the **interface and logic** WITHOUT adding new objects, structures or entities; complement vanilla without breaking it. Owner, verbatim:

> mejorar la interfaz y logica, sin agregar "objectos,estructuras,entidades" nuevas, si no que complementarlas sin romper el sistema vanilla.

Consequence: Abysmal Security is a **control/interface/logic layer over existing vanilla systems** (prisoners, anomalies, allowed areas, apparel, combat orders) plus optional compatibility with other mods. It adds **no new buildings, items, pawns or world objects**; every candidate below manipulates or displays vanilla state.

## Areas under investigation (owner list, verbatim)

> todo sobre los prisioneros, zonas autonomas en defensa y evacuacion, usar apis para vestir, complementar mods para mejorar el comportamiento en combate.

- **Prisoners (everything about them):** sits on vanilla prisoner/guest tracking (`Pawn_GuestTracker`), food restrictions, medical care and interaction modes. A control layer can list, filter, locate, show basic health and apply treatment policies.
- **Autonomous zones for defense and evacuation:** sits on vanilla allowed areas (`AreaManager`, `Area_Allowed`) and the safe-zone module extracted from Abysmal Ordered Work. A control layer can switch/assign areas on threat and restore on calm, reusing safe-zone triggers instead of duplicating them.
- **Dressing via APIs:** sits on vanilla apparel APIs (`Pawn_ApparelTracker`). A control layer can make forcing apparel on prisoners/pawns more convenient and easier to review, without new apparel items.
- **Combat behaviour complement:** sits on vanilla draft/orders and existing combat mods. A control layer can add optional adapters/orders (auto-engage toggle, guard positions, friendly-fire awareness) without building a combat AI (README non-goal).
- **Anomalies (owner added them to the prisoner panel):** sits on Anomaly DLC containment/study (holding platforms, inhibitors, study benches); a control layer can list entities, show containment/study status and offer adapted actions except feeding.

## Requested prisoner/anomaly features (owner list, unordered)

Owner list, verbatim:

> algunas caracteristica especificas no ordenadas son.
> panel para listar prisioneros y anomalias por separado por tipo, permite visualizarlos y libera algunas acciones: gestionar el trato(alimenticio,medicinal basico y  como tratarlos), conocer su estado de salud basico. si son anomalias practicamente lo mismo adaptado a ellos exepxo la alimentacion.
> facil busqueda gracias a la interuez igual que work tab, que con un toque se localizen.
> capturar prisioneros sin necesidad de meterlo a la carcel, las anomalias por su comportamiento, si necesitan sser llevado a una celda.
> permitir vestir de manera mas comoda los prisioneros, esto facilitando su cuidados.
> los exclavos no entran en esta categoria, son equivalente a colonos que se pueden rebelar, pero son controlables.
> si notas, la mayoria de problemas que yo considere esta relacionado al sistema mas util de rimworld para obtener recursos y poblacion, pero esta escazamente controlado.

Candidate requirements (proposals, awaiting owner decisions):

- **P1 — Combined panel by type:** list prisoners and anomalies separately, by type; view them and unlock actions.
- **P2 — Treatment actions:** manage treatment (food, basic medical, how they are treated); show basic health status for each prisoner.
- **P3 — Anomaly panel:** same as prisoners adapted to anomalies, except feeding (owner wording above).
- **P4 — Fast search and locate:** Work-tab-style quick search; one touch locates the pawn/entity on the map.
- **P5 — Capture prisoners without a cell:** capture without first building or assigning a prison cell.
- **P6 — Anomaly capture/handling by behaviour:** handle anomalies according to their behaviour; decide whether they must be carried to a cell.
- **P7 — Dress prisoners comfortably:** make dressing prisoners easy to manage to ease their care.
- **P8 — Slaves excluded:** slaves are NOT in this category; they are colonist-equivalents that can rebel but are controllable. The UI must keep the prisoner/slave distinction explicit.

Owner's note on why this matters: most of his concerns relate to RimWorld's most useful system for obtaining resources and population, which is barely controlled (quoted above). Owner also asked: "si podes investigar mas elementos que podria entrar en security sin agrgar estructura ni objecto seria util. y mods que podriamos complementar para un mejor comportamiento." — see the researched candidates and mods review below.

## Out of scope / deferred by the owner

- **Slaves:** explicitly excluded from the prisoner/anomaly category (colonist-equivalent, can rebel, controllable).
- **Medical/hospital extras:** only with **AbysmalMedicine**, not in Security. Owner, verbatim:

> caracteristica extras sobre medicina y hospitales no quisiera agregarlo sin el mod relacionado...
> pero me interesaria un mejor control, por ejemplo si un prisionero tiene un problema de salud no tratable, no deberia estar en cama para enfermos siempre, provoca que otro prisionero que si lo necesite no pueda usarlo, pero es un tema tan raro que lo dejare para abysmalMedicine para ajustar esos casos.

  Boundary example kept: a prisoner with an untreatable health problem should not occupy a sick bed forever and block another prisoner — the owner leaves that rare case to AbysmalMedicine. Security may show basic health status (P2) but does not own hospital/triage rules.
- **No new structures, objects or entities** (objective): no new buildings, items, pawns, world objects or parallel job/combat system.

## Additional candidate elements (researched, no new structures/objects)

All are **[P] proposals**, not committed scope, and must respect performance first (owner decision 10): event-driven, cached, **no per-tick full-map scans**.

1. **[P] Prisoner overview filters/columns + locate-camera action:** Work-tab-style list with search, sorting and one-click camera jump. Vanilla: `MainTabWindow`, `Pawn_GuestTracker`, camera jump. (Covers P1/P2/P4.)
2. **[P] Treatment presets and per-prisoner overrides:** presets for food restriction, medical care, interaction mode and surgery policy, with per-prisoner overrides. Vanilla: `FoodRestrictionDatabase`, `MedicalCareCategory`, `PrisonerInteractionMode`, surgery/bill policy. Duplicate risk: Prisoner Management Panel 3523828989.
3. **[P] Basic health summary:** bleeding, immunity, downed, disease/conditions in the list without duplicating AbysmalMedicine. Vanilla: `Pawn_HealthTracker`, `HediffSet` read-only.
4. **[P] Capture without a prison cell:** downed-arrest order and temporary sleeping spot/anesthesia handling, no cell required first. Vanilla: arrest float option/job, `Building_Bed`, `Pawn_GuestTracker`. Reference/duplicate risk: Arrest Here 2563157350.
5. **[P] Prisoner dress/apparel control:** force-wear apparel via vanilla `Pawn_ApparelTracker` (`Wear`/`TryDrop`), remove/soften the faction penalty when forcing wear, store displaced apparel in inventory. Reference/duplicate risk: I'm Trying To Save You! 3534863993, dye policy 3847556088.
6. **[P] Anomaly containment overview:** entity type, containment strength, study progress, holding-platform/inhibitor status. Vanilla Anomaly DLC: holding platforms, `CompHoldingPlatformTarget`, inhibitor/study bench. No dedicated anomaly panel found on Steam (opportunity).
7. **[P] Anomaly treatment-like actions except feeding:** containment/study/handling actions adapted per entity type; no feeding action. Vanilla Anomaly DLC entity comps (exact names to verify at design time).
8. **[P] Allowed-area automation for defense/evacuation:** threat detected -> assign area; threat cleared -> restore, reusing the safe-zone module extracted from Abysmal Ordered Work. Vanilla: `AreaManager`, `Area_Allowed`, safe-zone triggers/API. Duplicate risk: AAAA 3264193512, Amazing Areas 3673117691, Don't Put Yourself in Danger! 3562094770.
9. **[P] Defense-zone assignment concept (later candidate):** from `defend-zone-assigner.md`, zone-value scoring and assignment for combat pawns/mechs; kept later per owner answer 2 and still gated on safe-zone layering.
10. **[P] Combat behaviour complements via optional adapters:** drafted auto-engage toggle, guard positions, friendly-fire avoidance, implemented as optional compatibility adapters/orders only when a module is approved (owner decision 6); no combat AI (README non-goal). References: Rules of Engagement 3809985752, Drafted AI 3546814024, AutoCombat 3677058122, Avoid Friendly Fire 1134165362/3532871145.
11. **[P] Explicit prisoner/slave distinction in UI:** separate labels/filters so controllable slaves are never mixed into the prisoner category. Vanilla: `Pawn.IsSlave`/`GuestStatus` (verify exact API).

## Existing mods review (local + Steam)

Scan scope: RimWorld 1.7.5041 rev1065 with Anomaly DLC present; ~216 installed mods scanned via `About.xml` (~12 relevant); NO licence file found for any local mod (About/top level). Steam research bounded; repositories listed where found. Licences were not stated for almost all Steam mods -> ideas only.

| Mod | Source | Id | Versions | Licence evidence | Overlap | Complement vs duplicate |
|---|---|---|---|---|---|---|
| Arrest Here (CPERS) | local | 2563157350 | 1.5/1.6/1.7 | no licence file | P5 capture without cell | duplicate of P5 idea; complement/credit, do not duplicate |
| Colony Manager overview tab (Mehni) | local | 1414302321 | 1.4-1.7 | no licence file | customizable overview listing colonists/prisoners | adjacent; reference for list UX |
| Prisoner resistance beliefs | local | 3841854931 | 1.6/1.7 | no licence file | prisoner resistance | adjacent only |
| VWE Non-Lethal | local | 2454918354 | 1.5/1.6 | no licence file | non-lethal capture | adjacent to P5 |
| Zone mass assign | local | 2853717952 | 1.5/1.6 | no licence file | mass assign zones | adjacent to area automation |
| Safe Temperature | local | 3003414541 | 1.5-1.7 | no licence file | temperature safe zone | not core overlap |
| dye policy | local | 3847556088 | 1.6/1.7 | no licence file | dressing policy | adjacent to P7 |
| Anomaly Mutations Expanded | local | 3836076384 | 1.6/1.7 | no licence file | anomaly mutations | adjacent (anomaly) |
| Anomaly-related mod (depends Anomaly DLC) | local | 3821100591 | not stated | no licence file | anomaly content | adjacent (anomaly) |
| Anomaly Patch | local | 3242000764 | 1.5-1.7 | no licence file | anomaly fixes | adjacent (anomaly) |
| Anomaly DLC-dependent mods | local | 3844425399, 3841078351, 3819707781, 3814428597, 3002697057 | not stated | no licence file | anomaly content | adjacent; not security control |
| Non-relevant local | local | NoVanillaHVAC, ParamedicCanRepair-1.7, harbinger tree xenotypes 3813857865 | - | no licence file | none | not security relevant |
| AAAA | local | 3264193512 | 1.4-1.7 | no licence file; "Redistribution of this MOD data is prohibited."; compiled only | area automation on threat | duplicate of candidate 8; ideas only |
| S&D Continued | local | 3232242247 | 1.0-1.7 | no licence file | auto-combat response | duplicate of combat complement; local `Source/` unread |
| Prisoner Management Panel | Steam | 3523828989 | 1.5-1.7 | no licence stated; repo radio14/RimWorldPrisonerManagementPanel | prisoner policy panel (food, blood/hemogen, interaction, surgery presets/auto-assign) | **direct duplicate risk** for P1/P2/candidate 2: complement via optional adapter, not duplicate |
| Prison Labor | Steam | 1899474310 | 1.0-1.7 | no licence stated; repo Aviuz/PrisonLabor | forced labour | avoid duplicating labour; no direct overlap with requested actions |
| Prison Expanded | Steam | 3827258534 | 1.7 only | no licence stated | security tiers, gangs, regime, labour/wages, sentences/parole, death row | overlaps prisoner management ambition; complement/avoid duplication |
| Amazing Areas | Steam | 3673117691 | 1.6/1.7 | no licence stated | area command center, automation, danger responses, conditional pawn assignment | duplicate risk for area automation (candidate 8) |
| Don't Put Yourself in Danger! | Steam | 3562094770 | 1.6 | no licence stated | two safe areas auto-assign during raids | duplicate risk for candidate 8 |
| I'm Trying To Save You! (Pawn Dressing Rework) | Steam | 3534863993 | 1.6 | no licence stated | removes faction penalty forcing wear, stores displaced apparel, records apparel | duplicate risk for candidate 5 |
| Rules of Engagement | Steam | 3809985752 | 1.7 | no licence stated | recoded Run-and-Gun/S&D/Dual Wield, auto-cast, friendly-fire | duplicate risk for combat complements |
| Drafted Auto-Combat | Steam | 3546270076 | 1.6 | no licence stated | drafted auto-combat | duplicate risk for combat complements |
| Drafted AI | Steam | 3546814024 | not stated | no licence stated | drafted AI | duplicate risk for combat complements |
| AutoCombat | Steam | 3677058122 | not stated | no licence stated | full auto draft/engage/position/retreat/undraft, formations | duplicate risk for combat complements |

Duplicate rule: **complement, never duplicate** — optional compatibility/adapters, credits and clean-room implementations only; no code copied; mods with "no licence stated" are ideas only. Duplicates to avoid: Prisoner Management Panel 3523828989 (already covers the prisoner policy panel), Prison Labor, Prison Expanded, AAAA, Amazing Areas, Don't Put Yourself in Danger!, and the combat mods (Rules of Engagement, Drafted AI, AutoCombat, Drafted Auto-Combat).

## Impact on previous scope decisions

The earlier decision set v1 = the whole safe-zone module and "safe-zone extraction first" (owner L12; `odd/tasks/safe-zone-extraction.md`, ready but not started). This new-day message widens the areas under investigation (prisoners, anomalies, autonomous zones, dressing APIs, combat complements) and **does not state the order**. Recorded: the extraction task stays ready and unchanged; the order (safe-zone extraction first vs prisoner/anomaly panel first) is an **open owner question (Q1)**. All earlier recorded decisions (clean break, clean-room/credits README only, no hard cross-mod deps, APIs per approved module, performance first, no legacy maintenance before publishing) still apply.

## Open questions for the owner

1. **Q1 — Order / first cut:** (a) safe-zone extraction first as decided before, then prisoner/anomaly panel; (b) prisoner/anomaly panel first; (c) parallel bounded slices.
2. **Q2 — Prisoner Management Panel 3523828989:** complement it (optional adapter/compat, not duplicate) or ignore it?
3. **Q3 — Panel shape:** own main tab like Work tab with search+locate, or a dialog window? Note: the earlier decision chose the extracted safe-zone dialog + ModSettings for safe zones; this new panel likely needs its own tab (revisits owner answer 3).
4. **Q4 — "Capture without a prison cell" scope:** arrest order + carry to a temporary spot, or full cell-less custody?
5. **Q5 — Anomaly scope:** overview/containment/study status only, or also transport/behaviour control?
6. **Q6 — Combat mods and dressing scope:** which combat mods to complement first (Rules of Engagement, Drafted AI, AutoCombat)? Is dressing via API for prisoners only or all pawns?

## Evidence gaps

- Licences: no licence file found for any local mod; Steam mods mostly "no licence stated" (only previously recorded exceptions: Achtung! MIT, Defensive Positions GPL-3.0, Avoid Friendly Fire GPL-3.0).
- No dedicated anomaly management/containment panel found on Steam (opportunity, not proof of absence).
- Local scan limited to `About.xml` (no source read; S&D Continued `Source/` stays unread); version fields not recorded for several local mods.
- Exact vanilla API names (e.g. `Pawn_GuestTracker`, `Pawn_ApparelTracker`, anomaly comps, `AreaManager`) are hints from exploration and must be verified at design time.
- Feature list is unordered owner input; P1-P8 and the researched candidates are **proposals** awaiting the owner's decisions Q1-Q6.
