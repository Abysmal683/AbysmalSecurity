# Abysmal Security — scope definition proposal (prisoners, anomalies, areas, dressing, combat)

Status: Scope definition decisions recorded (owner answered Q1-Q7); documentation only, no code.
Related: `odd/tasks/workspace-scaffold.md` (S3, T14, T15, T17, L13, L14, L16), `odd/tasks/scope-assessment.md`, `odd/tasks/scope-discussion.md`, `odd/tasks/safe-zone-extraction.md`, `../../AbysmalOrderedWork/odd/tasks/defend-zone-assigner.md`, `README.md`.

## Owner decisions (recorded)

- **Q1 — Order / first cut:** `Safe zones primero` — the previous decision stands: extract the safe-zone module first, then the prisoner/anomaly panel.
- **Q2 — Prisoner Management Panel 3523828989:** verbatim: `primero investigar todo lo que ofrece, de ahi decidir si hacer uno propio mas famili friendly, o complementarlo o tener uno propio y permitir agregar ese. posiblemente la ultima para asi dar libertad si hay mejores opciones.` — investigate its full feature set first, then decide own panel / complement / own panel plus optional interop, leaning to an own panel with optional interop.
- **Q3 — Panel shape:** `Pestaña propia con búsqueda` — own Security tab (`MainButtonDef` + `MainTabWindow`) with a Work-tab-style list of prisoners and anomalies, search and one-click locate.
- **Q4 — Capture without a prison cell:** verbatim: `basandome en un mod, arrestas en el sitio con una accion. y despues se traslada si hay alguien disponible. para arrestrarlo debe cumplir el requerimiento minimo "estar incapacitado o no agresivo". esto permite capturar gente derribada o si estan calmadas sin llevarlas directa a la prision, esta ultima tiene su comportamiento vanilla, si un prisionero capaz de caminar esta suelto, tratara de uir.` — a site arrest action whose minimum requirement is that the target is incapacitated or non-aggressive; transport afterwards only if someone is available; captures downed or calm people without taking them straight to prison; the prison keeps its vanilla behaviour (a loose prisoner able to walk tries to escape).
- **Q5 — Anomalies scope:** `Vista + estado + avisos (recomendado)` — list entities by type, show containment/study/platform status, adapted actions except feeding, warn when transport to a cell is needed; read-only vanilla state, no new structures.
- **Q6 — Combat complement:** `Evaluar primero` — no decision yet; evaluate the combat mods in detail before deciding what to complement.
- **Q7 — Dressing scope:** `Solo prisioneros` — prisoners only; vanilla `Pawn_ApparelTracker` `Wear`/`TryDrop`; remove the faction penalty when forcing wear.

## Mod objective

Improve the **interface and logic** WITHOUT adding new objects, structures or entities; complement vanilla without breaking it. Owner, verbatim:

> mejorar la interfaz y logica, sin agregar "objectos,estructuras,entidades" nuevas, si no que complementarlas sin romper el sistema vanilla.

Consequence: Abysmal Security is a **control/interface/logic layer over existing vanilla systems** (prisoners, anomalies, allowed areas, apparel, combat orders) plus optional compatibility with other mods. It adds **no new buildings, items, pawns or world objects**; every candidate below manipulates or displays vanilla state.

## Areas under investigation (owner list, verbatim)

> todo sobre los prisioneros, zonas autonomas en defensa y evacuacion, usar apis para vestir, complementar mods para mejorar el comportamiento en combate.

- **Prisoners (everything about them):** sits on vanilla prisoner/guest tracking (`Pawn_GuestTracker`), food restrictions, medical care and interaction modes. A control layer can list, filter, locate, show basic health and apply treatment policies.
- **Autonomous zones for defense and evacuation:** sits on vanilla allowed areas (`AreaManager`, `Area_Allowed`) and the safe-zone module extracted from Abysmal Ordered Work. A control layer can switch/assign areas on threat and restore on calm, reusing safe-zone triggers instead of duplicating them.
- **Dressing via APIs:** sits on vanilla apparel APIs (`Pawn_ApparelTracker`). A control layer can make forcing apparel on prisoners/pawns more convenient and easier to review, without new apparel items. Prisoner dressing is unaffected by Rules of Engagement (RoE affects player-controlled pawns and weapon loadouts/its Assign-tab `ASA_WeaponPolicy` column only; prisoners are not player-controlled) and must never depend on Simple Sidearms or touch RoE's weapon/loadout state; if dressing ever expands to colonists, coordinate with RoE's Assign tab columns (Outfit column + `ASA_WeaponPolicy`) — see `odd/tasks/analysis-rules-of-engagement.md`.
- **Combat behaviour complement:** sits on vanilla draft/orders and existing combat mods. A control layer can add orders/coordination without building a combat AI (README non-goal). Decided against Rules of Engagement 3809985752 (see `odd/tasks/analysis-rules-of-engagement.md`): RoE covers stances, loadouts, squads, guards, bodyguards, dual-wield, walk-and-fire and overwatch; Security does **not** duplicate any of it, RoE stays **independent** (no adapter, no Harmony added by Security), and the combat complement stays at **zones/evacuation/orders** level (owner answers to the RoE analysis Q1-Q4).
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

Candidate requirements (owner decisions Q2-Q7 recorded above):

- **P1 — Combined panel by type (Q3):** own Security tab (`MainButtonDef` + `MainTabWindow`) listing prisoners and anomalies separately, by type; view them and unlock actions.
- **P2 — Treatment actions (Q2):** manage treatment (food, basic medical, how they are treated); show basic health status for each prisoner. Prisoner Management Panel 3523828989 handling per Q2: investigate its full feature set first, then decide own panel / complement / own panel plus optional interop, leaning to an own panel with optional interop.
- **P3 — Anomaly panel (Q5):** view + state + warnings only: list anomalies by type, show containment/study/platform status, adapted actions except feeding, warn when transport to a cell is needed; read-only vanilla state, no new structures.
- **P4 — Fast search and locate (Q3):** Work-tab-style quick search in the own Security tab; one touch locates the pawn/entity on the map.
- **P5 — Capture prisoners without a cell (Q4):** site arrest action whose minimum requirement is that the target is incapacitated or non-aggressive; transport afterwards only if someone is available; captures downed or calm people without taking them straight to prison; the prison keeps its vanilla behaviour (a loose prisoner able to walk tries to escape).
- **P6 — Anomaly capture/handling by behaviour (Q5):** view + state + warnings only; warn when transport to a cell is needed; adapted actions except feeding; no new structures.
- **P7 — Dress prisoners comfortably (Q7):** prisoners only; vanilla `Pawn_ApparelTracker` `Wear`/`TryDrop`; remove the faction penalty when forcing wear.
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

All are **[P] proposals**; the owner decisions recorded above narrow some of them (Q4, Q5, Q7) and the rest remain proposals/design work. All must respect performance first (owner decision 10): event-driven, cached, **no per-tick full-map scans**.

1. **[P] Prisoner overview filters/columns + locate-camera action (Q3):** own Security tab with Work-tab-style list, search, sorting and one-click camera jump. Vanilla: `MainTabWindow`, `MainButtonDef`, `Pawn_GuestTracker`, camera jump. (Covers P1/P2/P4.)
2. **[P] Treatment presets and per-prisoner overrides:** presets for food restriction, medical care, interaction mode and surgery policy, with per-prisoner overrides. Vanilla: `FoodRestrictionDatabase`, `MedicalCareCategory`, `PrisonerInteractionMode`, surgery/bill policy. Duplicate risk: Prisoner Management Panel 3523828989; per Q2 investigate its full feature set first, then decide own/complement/own+interop, leaning to an own panel plus optional interop.
3. **[P] Basic health summary:** bleeding, immunity, downed, disease/conditions in the list without duplicating AbysmalMedicine. Vanilla: `Pawn_HealthTracker`, `HediffSet` read-only.
4. **[P] Capture without a prison cell (Q4 decided):** site arrest action requiring the target to be incapacitated or non-aggressive; transport afterwards only if someone is available; no cell required first; vanilla prison behaviour unchanged. Vanilla: arrest float option/job, `Building_Bed`, `Pawn_GuestTracker`. Reference/duplicate risk: Arrest Here 2563157350.
5. **[P] Prisoner dress/apparel control (Q7 decided):** prisoners only; force-wear apparel via vanilla `Pawn_ApparelTracker` (`Wear`/`TryDrop`), remove the faction penalty when forcing wear, store displaced apparel in inventory. Reference/duplicate risk: I'm Trying To Save You! 3534863993, dye policy 3847556088.
6. **[P] Anomaly containment overview (Q5 decided):** view + state + warnings only: entity type, containment strength, study progress, holding-platform/inhibitor status; read-only vanilla state, no new structures. Vanilla Anomaly DLC: holding platforms, `CompHoldingPlatformTarget`, inhibitor/study bench (verify exact APIs at design time). No dedicated anomaly panel found on Steam (opportunity).
7. **[P] Anomaly treatment-like actions except feeding (Q5 decided):** adapted actions except feeding; warn when transport to a cell is needed; containment/study/handling actions adapted per entity type; no new structures. Vanilla Anomaly DLC entity comps (exact names to verify at design time).
8. **[P] Allowed-area automation for defense/evacuation:** threat detected -> assign area; threat cleared -> restore, reusing the safe-zone module extracted from Abysmal Ordered Work. Vanilla: `AreaManager`, `Area_Allowed`, safe-zone triggers/API. Duplicate risk: AAAA 3264193512, Amazing Areas 3673117691, Don't Put Yourself in Danger! 3562094770.
9. **[P] Defense-zone assignment concept (later candidate):** from `defend-zone-assigner.md`, zone-value scoring and assignment for combat pawns/mechs; kept later per owner answer 2 and still gated on safe-zone layering.
10. **[P] Combat behaviour complements (Q6 partially decided):** Rules of Engagement 3809985752 is analysed and decided (`odd/tasks/analysis-rules-of-engagement.md`): it covers stances, loadouts, squads, guards, bodyguards, dual-wield, walk-and-fire and overwatch; Security does **not** duplicate it, RoE stays **independent** (no adapter, no Harmony added by Security) and the combat complement stays at **zones/evacuation/orders** level. No own combat AI (README non-goal). Still open: evaluate Drafted AI 3546814024, AutoCombat 3677058122 and Drafted Auto-Combat 3546270076 in detail before deciding anything further; any complement stays as optional compatibility/orders only when a module is approved (owner decision 6). References: Rules of Engagement 3809985752, Drafted AI 3546814024, AutoCombat 3677058122, Drafted Auto-Combat 3546270076, Avoid Friendly Fire 1134165362/3532871145.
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
| Rules of Engagement | Steam | 3809985752 | 1.7 | no licence stated | recoded Run-and-Gun/S&D/Dual Wield, auto-cast, friendly-fire; decided: covers stances/loadouts/squads/guards/bodyguards/dual-wield/walk-and-fire/overwatch (see `analysis-rules-of-engagement.md`) | duplicate risk avoided: Security does not duplicate it, RoE stays independent (no adapter, no Harmony), combat complement stays zones/orders level |
| Drafted Auto-Combat | Steam | 3546270076 | 1.6 | no licence stated | drafted auto-combat | duplicate risk for combat complements |
| Drafted AI | Steam | 3546814024 | not stated | no licence stated | drafted AI | duplicate risk for combat complements |
| AutoCombat | Steam | 3677058122 | not stated | no licence stated | full auto draft/engage/position/retreat/undraft, formations | duplicate risk for combat complements |

Duplicate rule: **complement, never duplicate** — optional compatibility/adapters, credits and clean-room implementations only; no code copied; mods with "no licence stated" are ideas only. Duplicates to avoid: Prison Labor, Prison Expanded, AAAA, Amazing Areas, Don't Put Yourself in Danger!, and the combat mods (Rules of Engagement, Drafted AI, AutoCombat, Drafted Auto-Combat). Prisoner Management Panel 3523828989 handling per Q2: investigate its full feature set first, then decide own panel / complement / own panel plus optional interop, leaning to an own panel with optional interop; combat complements per Q6 are deferred pending detailed evaluation of Rules of Engagement 3809985752, Drafted AI 3546814024, AutoCombat 3677058122 and Drafted Auto-Combat 3546270076.

## Impact on previous scope decisions

The earlier decision set v1 = the whole safe-zone module and "safe-zone extraction first" (owner L12; `odd/tasks/safe-zone-extraction.md`, ready but not started). This new-day message widens the areas under investigation (prisoners, anomalies, autonomous zones, dressing APIs, combat complements). Recorded: the extraction task stays ready and unchanged; Q1 is decided (`Safe zones primero`): the safe-zone extraction comes first, then the prisoner/anomaly panel (Q3 own Security tab with search/locate; Q4 site arrest action with minimum requirement; Q5 anomalies view + state + warnings only; Q6 combat complement deferred pending mod evaluation; Q7 dressing prisoners only; Q2 Prisoner Management Panel investigated feature-by-feature first). All earlier recorded decisions (clean break, clean-room/credits README only, no hard cross-mod deps, APIs per approved module, performance first, no legacy maintenance before publishing) still apply.

## Remaining work after the decisions

- **(a) First cut stays the safe-zone extraction:** `odd/tasks/safe-zone-extraction.md` stays ready and starts on the owner's go (Q1: `Safe zones primero`); no code extracted yet.
- **(b) Then the prisoner/anomaly panel design (own tab, P1-P8):** own Security tab (`MainButtonDef` + `MainTabWindow`) with Work-tab-style list of prisoners and anomalies by type, search and one-click locate (Q3); treatment actions and basic health (P2); slaves excluded (P8).
- **(c) Investigate Prisoner Management Panel 3523828989 feature-by-feature before designing:** compare its full feature set (food, blood/hemogen, interaction, surgery presets/auto-assign and anything else it offers) before deciding own panel / complement / own panel plus optional interop, leaning to an own panel with optional interop (Q2).
- **(d) Combat complement (Q6, revised by the RoE decisions):** Rules of Engagement 3809985752 is decided in `odd/tasks/analysis-rules-of-engagement.md` (owner answered Q1-Q4): RoE covers stances, loadouts, squads, guards, bodyguards, dual-wield, walk-and-fire and overwatch; Security does **not** duplicate it; RoE stays **independent** (no adapter, no Harmony added by Security); the combat complement stays at **zones/evacuation/orders** level with no own combat AI. Still open: evaluate Drafted AI 3546814024, AutoCombat 3677058122 and Drafted Auto-Combat 3546270076 in detail before deciding any further combat complement.
- **(e) Capture-without-cell design details (Q4):** site arrest action, minimum requirement (target incapacitated or non-aggressive), transport only if someone is available, vanilla prison behaviour unchanged (a loose prisoner able to walk tries to escape).
- **(f) Anomaly panel design details (Q5):** view + state + warnings only; adapted actions except feeding; warn when transport to a cell is needed; read-only vanilla state, no new structures; verify exact vanilla containment/study/platform APIs at design time.
- **(g) Dressing design rule (RoE-independent):** prisoner dressing is unaffected by Rules of Engagement (RoE affects player-controlled pawns and weapon loadouts/its Assign-tab `ASA_WeaponPolicy` column only; prisoners are not player-controlled); it must never depend on Simple Sidearms and must never touch RoE's weapon/loadout state (vanilla `Pawn_ApparelTracker` `Wear`/`TryDrop` only, owner Q7); if dressing ever expands to colonists, coordinate with RoE's Assign tab columns. Analysis in `odd/tasks/analysis-rules-of-engagement.md` ("Simple Sidearms and apparel/dressing impact").

## Evidence gaps

- Licences: no licence file found for any local mod; Steam mods mostly "no licence stated" (only previously recorded exceptions: Achtung! MIT, Defensive Positions GPL-3.0, Avoid Friendly Fire GPL-3.0).
- No dedicated anomaly management/containment panel found on Steam (opportunity, not proof of absence).
- Local scan limited to `About.xml` (no source read; S&D Continued `Source/` stays unread); version fields not recorded for several local mods.
- Exact vanilla API names (e.g. `Pawn_GuestTracker`, `Pawn_ApparelTracker`, anomaly comps, `AreaManager`) are hints from exploration and must be verified at design time.
- Feature list is unordered owner input; P1-P8 and the researched candidates are proposals, now scoped by the owner's answers Q1-Q7 (recorded above); exact vanilla API names (anomaly containment/study comps, `Pawn_ApparelTracker`, `Pawn_GuestTracker`, `AreaManager`) still need verification at design time.
