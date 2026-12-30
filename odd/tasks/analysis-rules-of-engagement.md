# Abysmal Security — mod analysis: Rules of Engagement (3809985752)

Status: Mod analysis decisions recorded (owner answered Q1-Q4); documentation only, no code.
Related: `odd/tasks/workspace-scaffold.md` (S3, S8, T16, T17, L15, L16), `odd/tasks/scope-prisoners-and-areas.md` (candidate 10, Q6 combat evaluation), `odd/tasks/scope-assessment.md`, `README.md`.

## Owner decisions (recorded)

- **Q1 — No duplicar RoE:** `Confirmar: no duplicar` — Security does not do stances, loadouts, squads, guards, bodyguards, dual-wield, walk-and-fire or overwatch; those stay Rules of Engagement's job.
- **Q2 — Defend-zone assigner:** `Mantener como candidato` — the defend-zone assigner stays a complementary later candidate, to be re-evaluated later as already decided.
- **Q3 — RoE adapter:** `Dejarlo independiente (recomendado)` — no hard dependency, no Harmony added by Security, no reflection adapter; Rules of Engagement stays fully independent.
- **Q4 — Combat level:** `Confirmar: zonas y órdenes` — the combat complement stays at zones / evacuation / orders level, with no own combat AI.

## Sources

- Workshop page: https://steamcommunity.com/sharedfiles/filedetails/?id=3809985752
- Third-party write-up/mirror: https://everget.net/en/posts/rules-of-engagement/
- Author repository (images plus a "hello" README only; no source, no LICENSE): https://github.com/Nibloe-Asunib/RulesOfEnagement
- Local install, About.xml read only: `D:/SteamLibrary/steamapps/workshop/content/294100/3809985752` (1.6 and 1.7 assemblies present)

## What it is and how it acts

Rules of Engagement (author asunib/AsuRim, packageId `asunib.RulesOfEngagement`, RimWorld 1.6/1.7) is a combat
and organisation overhaul that changes only **player-controlled pawn AI** (colonists, mechanoids, trained
animals), adding automatic attack strategies to reduce micro. It began as a personal recode of Run and Gun,
Search and Destroy and Dual Wield, with inspiration from Simple Sidearms and Guarding Pawns, folded into one
native system. It is a self-contained mod, **not** a framework other mods call.

- **Stances** — chosen from the draft bar: Hold, Engage, Brawl, Ambush, Priority, Hunt, Breach, Escort,
  Immobilise, Suppress, Covering, Medic, Overwatch (hold fire until an enemy enters a designated area) and
  VIP/bodyguard formations.
- **Loadouts** — weapon + sidearm + stance + retreat-health threshold; assigned from the Assign tab or an
  in-combat gizmo; auto-switch by range and revert; dual-wield with two hands and walk-and-fire with
  skill-scaled accuracy/cooldown penalties.
- **Squads** — one-click stance for a group, squad overwatch area, per-pawn fallback positions, members rotate
  out for sleep/food/work.
- **Guards** — stationary posts and patrol routes; mechanoid posts can charge them.
- **Bodyguards** — ring, screen, wedge, column, box, bastion, diamond and echelon formations around a
  protected pawn.
- **Compatibility note** — mostly compatible with Combat Extended (CE dual-wielded guns fire sequentially).

## What it integrates, replaces or requires

- **Requires** Harmony only (`brrainz.harmony`, per local `About.xml` `modDependencies`/`loadAfter`).
- **Declared incompatible** (`About.xml` `incompatibleWith`): `Owlchemist.Tacticowl`, `PeteTimesSix.SimpleSidearms`,
  `roolo.RunAndGun`, `roolo.SearchAndDestroy`, `roolo.DualWield`, `MemeGoddess.DualWield`,
  `MemeGoddess.SearchAndDestroy`, `Thek.GuardingP`, `Mlie.RunAndHide`, `fed1sPlay.PawnTargetFix`.
- It does **not** bundle, depend on or call the recoded mods; it re-implements their functionality and declares
  them incompatible.
- Implication for the owner: Run and Gun / Search and Destroy / Dual Wield / Simple Sidearms / Guarding Pawns
  must **not** be installed alongside Rules of Engagement — it already replaces them.

## API surface and licence

- **No API/framework surface found**: no published API, no source distributed (DLL only), repo holds images
  and a placeholder README.
- **Licence: none stated** (no LICENSE in the repository, none on the Workshop page). Credits: rewritten code
  from Owlchemist's Tacticowl (Search and Destroy, Dual Wield, Run and Gun) modernised for 1.6; sidearm/loadout
  original, inspired by Simple Sidearms; guarding system original, inspired by Guarding Pawns.
- **Clean-room rule**: ideas and credits only, never code.

## Overlap with Abysmal Security candidates

| Security candidate | Rules of Engagement coverage | What Security must NOT duplicate | What remains a real gap |
|---|---|---|---|
| Auto-engage / combat behaviour | Covered (stances, Engage/Overwatch, walk-and-fire, dual-wield) | Any combat AI, auto-attack toggle, stances, walk-and-fire | Orders-level complements only (zone/evacuation/orders) |
| Guard positions | Covered (posts + patrol routes, mechanoid posts) | Guard posts and patrol routes for player pawns | — |
| Defend-zone assigner | No — RoE guards are posts/patrols for player pawns, not zone assignment for allied mechs/combat pawns | Nothing; overlap is adjacent, so the assigner stays **complementary, less necessary** | Zone-value scoring + zone assignment to allied mechs/combat pawns (owner Q2: kept as a later candidate) |
| Safe zones / evacuation | No | Nothing | Safe zones + threat-triggered area switching and restore, evacuation automation |
| Autonomous zones for defense | No (roving squads/overwatch areas are combat micro, not allowed-area logic) | Squad-level stance spreads | Allowed-area automation for defense |
| Dressing (prisoners) | No | Nothing | Prisoner dressing via `Pawn_ApparelTracker` |
| Prisoner / anomaly panel | No | Nothing | Panel, capture without a cell, anomaly containment view |

## Value proposition for Security next to RoE

- Security does not duplicate stances, loadouts, squads, guards, bodyguards, dual-wield, walk-and-fire or
  overwatch; those are covered by Rules of Engagement.
- Real value stays in: safe zones + threat-triggered area switching/restore and evacuation automation;
  optional defend-zone assignment for allied mechs/combat pawns; the prisoner/anomaly control panel (capture
  without a cell, anomaly containment view, warnings); prisoner dressing via vanilla APIs.
- No hard dependency and no Harmony requirement added by Security unless a later module actually needs it
  (owner Q3: RoE stays fully independent, no adapter).
- No adapter with RoE: RoE publishes no API, and the owner decided to leave it independent (Q3).
- Combat complement work stays at zone/evacuation/orders level (owner Q4; README non-goal: no full combat-AI
  overhaul).

## Remaining work after the decisions

- **No RoE duplication (Q1 `Confirmar: no duplicar`):** Security does not implement stances, loadouts,
  squads, guards, bodyguards, dual-wield, walk-and-fire or overwatch; Rules of Engagement stays the mod
  that covers them.
- **RoE stays independent (Q3 `Dejarlo independiente (recomendado)`):** no hard dependency, no Harmony
  added by Security, no reflection adapter. The two mods can be installed side by side and never call
  each other.
- **Defend-zone assigner stays a later candidate (Q2 `Mantener como candidato`):** kept as a
  complementary candidate (zone-value scoring and zone assignment for allied mechs/combat pawns, which
  RoE does not do), re-evaluated later as already decided.
- **Combat complement stays at zones/orders level (Q4 `Confirmar: zonas y órdenes`):** zones,
  evacuation and orders only; no own combat AI (README non-goal).
- **Next:** the **safe-zone extraction cut** (`odd/tasks/safe-zone-extraction.md`) starts on the owner's
  go; after it, the **prisoner/anomaly panel design** (`odd/tasks/scope-prisoners-and-areas.md`,
  Q1 `Safe zones primero`, Q3 own Security tab). No code, no extraction, no integration yet.

## Unverified claims (flagged)

- Per-weapon and global disable-move-and-fire settings detail: **unverified** (DLL only; settings text is
  largely hardcoded in `TacticsPage.Draw`, full settings/keybindings list not extracted).
- Auto-engage details (friendly-fire handling, cover selection, allowed areas, prisoner handling): **not
  documented** in the retrieved sources.
- Update date/changelog: not extracted (the EverGet mirror lists v14.11.2026, **unverified**).
