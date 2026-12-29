# Map Security Suite — Notes

Status: idea and reference list. No code, not installed.

## Vision

Make it easier to guide colonists through chaos and make them a little more autonomous, while keeping a focused scope.

Themes:

1. **Evacuation / allowed-area automation** in response to threats.
2. **Autonomous combat response** with manual override.
3. **Awareness / alerts** for threats and map problems.
4. **Emergency policies** (work, schedule, outfits, areas, drugs) if integrated.
5. **Guard/patrol/defensive positions** only if they stay within the focus.

Non-goal: a full combat-AI overhaul or a parallel job system.

## Reference mods

| Mod | Workshop | Versions | Role / why it matters |
|---|---|---|---|
| **AAAA (Allowed Area Automatic Adapter)** | 3264193512 | 1.6; updated Nov 2025 | Automatically switches allowed areas on threat onset: raiders, manhunter packs, predator attacks, hostile pods, mechanoid clusters, insect hives. Uses paired names `name` / `name#safe`; restores after threat. Lightweight; compatible Better Pawn Control. License: verify. |
| **Search and Destroy** (Roolo) | 1467764609 | 1.6 (old) | Toggle auto-attack for drafted pawns; uses vanilla AI; manual orders still possible; separate melee/ranged buttons. Original author allows code/icon use but not exact copies; verify. |
| **Search and Destroy (Continued)** | 3232242247 | 1.5/1.6 | Continued version; Harmony; no HugsLib. |
| **Search and Destroy - Reworked** | 3812804328 | 1.6/1.7 | Independent rework; Harmony; API; current 1.7 reference. |
| **MoreAlerts** | 2324527518 | 1.4/1.6-ish; discontinued | Rich alert taxonomy: hostiles by race, doors, hot/cold, predators, rockets, downed foreigners, escaping prisoners, immunity/fatal conditions, bleed death, rest until healed, building damage, fire, power, etc. **No license** on repo per comments → ideas only, from scratch. |
| **Better Pawn Control** | 1541460369 | 1.6/1.7? | Policies for work/schedule/outfits/areas/drugs/food; emergency button; MIT. Good reference for emergency policies. |
| **Achtung!** | (verify) | 1.6 | Manual draft/command UX; reference only. |
| **Defensive Positions** | (verify) | 1.6 | Guard/defensive position assignment; adjacent. |
| **Run and Gun / Tacticowl** | (verify) | 1.6/1.7? | Combat movement/auto-engage; adjacent; Tacticowl bundles Search and Destroy. |
| **Animals Search and Destroy** | 2716194645 | 1.6 | Extends S&D to animals; reference. |
| **Avoid Friendly Fire** | (verify) | 1.6 | Targeting safety; adjacent. |

## Candidate scope

- **Threat board / alerts**: hostiles by type, downed friendlies, fire, prisoners escaping, temperature, power, immunity/fatal conditions, building damage.
- **Evacuation profiles**: civilian/child/pet areas; soldier areas; `safe` pairs; restore after threat.
- **Autonomous response**: toggle for drafted/ranged/melee; manual override always wins; undraft disables.
- **Emergency policies**: optional BPC integration; do not duplicate its policy engine.
- **Guard/patrol**: only if it stays lightweight; assign positions/areas, no full tactical AI.
- **Integration**: Ordered Work roles (security/guard/doctor), MedicineSuite (triage/rescue), but no hard dependencies.

## Key questions

1. Is the scope **combat/evacuation + alerts**, or **integral map safety** (fire, infestations, temperature, prisoners, animals, health)?
2. Autonomy levels: Observe / Suggest / Semi / Auto? Manual override always wins.
3. Replace AAAA/S&D/MoreAlerts, or provide a hub/adapters?
4. Which vanilla systems are the substrate: allowed areas, alerts, lord/job system, drafting, think trees?
5. UI: alert board, response profiles, area pairs, patrol/guard posts, map overlays?
6. Compatibility: AAAA, S&D, MoreAlerts, Better Pawn Control, Achtung!, Combat Extended, Tacticowl.
7. Relation to Ordered Work and MedicineSuite: separate mods with optional bridges.
8. Performance: event-driven, no per-tick scans; cache threats; avoid full-map scans.

## Principles

- From scratch. No code copying from AAAA/MoreAlerts (license unclear/no license), S&D (permission limits), or others.
- Vanilla substrate; no parallel AI/job system.
- Manual override always wins; no forced actions without opt-in.
- Additive first: alert board/evacuation profiles; no vanilla tab replacement.
- Soft dependencies/adapters; no hard dependency.
- Performance: threat events, caches, no per-tick full-map scans.
- Credits for ideas; clean-room implementations.

## Licensing notes

- AAAA: license not confirmed; verify before reuse; likely patterns only.
- Search and Destroy (Roolo): code/icon use allowed with restrictions; no exact copies; verify.
- S&D Continued/Reworked: verify licenses; reworked preserves upstream notices.
- MoreAlerts: no license; ideas only.
- Better Pawn Control: MIT.
- Others: verify; clean-room preferred.

## Next steps

- Read local downloads' `About.xml`, source/Defs, and licenses.
- Decide scope: combat/evacuation + alerts first vs integral map safety.
- Pick the first vertical slice: threat board + evacuation profile + manual override.
- Define autonomy levels and emergency policy integration.
- Prototype only after scope is clear.
