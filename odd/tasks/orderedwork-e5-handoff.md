# Abysmal Ordered Work — E5 handoff (strip safe zones + per-pawn adapter)

Status: Handoff for Abysmal Ordered Work (repo `D:/RimWorld_ModProjects/AbysmalOrderedWork`) — E5 strip safe zones + per-pawn adapter. **Owner-approved KEY CHANGE for the Ordered Work repo; this document is the contract.** The Security side is complete (commits `33c0523..4dc2ef4`). Do not change the Security repo during E5; if an API gap is found, report it back to Security instead of referencing Security internals.

## 1. What Security now owns (`packageId Abysmal683.AbysmalSecurity`)

- **Core** (`Source/Abysmal.Security.Core/`): `SafeZoneRules.cs`, `SafeZoneRules.Effective.cs`, `SafeZoneRules.Scope.cs`, `SafeZoneRules.Zones.cs`, `SafeZoneBindings.cs`, `SafeZoneFeatureRules.cs`, `SafeZoneSwitches.cs`, `ModuleSwitches.cs`.
- **Runtime** (`Source/Abysmal.Security/`): `AbysmalSecurityMod.cs` (+ `.SettingsWindow.cs`), `AbysmalSecuritySettings.cs`, `AbysmalSecurityLog.cs`; `Data/SafeZoneModels.cs`, `Data/SafeZoneDataRules.cs`, `Data/AbysmalSecurityGameComponent.cs` (`schemaVersion` 1, defaults `[Home]` / enabled Off); `Services/SafeZoneStore.cs`, `Services/SafeZoneApi.cs` (rule registry, `SafeZoneChanged` event, `Evaluate`/`ApplySafeZone`/`EffectiveKeys` forwarders), `Services/SafeZoneAssignmentService.cs` (safe-zone subset), `Services/SafeZoneService.cs` / `.Resolution.cs` / `.Lifecycle.cs`, `Services/SafeZoneTriggers.cs`, `Services/SafeZoneConsumerApi.cs`.
- **UI**: `UI/Dialog_SafeZoneManager.cs`, `Dialog_SafeZoneCandidatePicker.cs`, `Dialog_SafeZoneScopePicker.cs`, `SafeZoneUi.cs`, `AbysmalSecurityText.cs`, `AbysmalSecurityMod.SettingsWindow.cs`.
- **Localization**: `Abysmal.Security.*` keys (84 keys each in EN/ES/ESLat, 83 code keys checked).
- No hard cross-mod dependency exists either way (Ordered Work is never referenced from Security; Security must never be referenced at compile time from Ordered Work).

## 2. Consumer API contract (`Abysmal.Security.Services.SafeZoneConsumerApi`)

Read `Source/Abysmal.Security/Services/SafeZoneConsumerApi.cs`; exact public surface:

- `public const string OwnerPackageId = "Abysmal683.AbysmalSecurity";`
- `public static bool IsAvailable { get; }` — true only when Security settings exist, `SafeZoneFeatureRules.IsSafeZoneFeatureEnabled(zoneSystemEnabled, safeZoneModuleEnabled)` is true and the switch graph safe-zone module node is enabled; false (caught) otherwise.
- `public static bool IsAuthoritativeOwner { get; }` — equals `IsAvailable` (Security is the source of truth while available).
- `public static SafeZonePawnState? GetPawnState(Pawn? pawn, Map? map)` — effective snapshot for the pawn on that map; null when unavailable, pawn/map null, map id invalid (`< 0`) or no game component.
- `public static SafeZoneMapState? GetMapState(Map? map)` — effective map snapshot; null under the same map/unavailable conditions.
- `public static bool HasRestoreMemory(Pawn? pawn, Map? map)` — true when the pawn has a remembered restore area on the map; false otherwise/unavailable.
- `public static List<string> GetCandidateNames(IEnumerable<string>? presentNames = null)` — safe-zone candidate names aggregated across loaded maps, trimmed and excluding present names; never null (empty list when unavailable; null `presentNames` allowed).
- `public static bool SetPawnOwnOverride(Pawn? pawn, Map? map, bool own)` — `true` enables the pawn's own override for the map; `false` clears it to inherit. False on unavailable/negative or no-op.
- `public static bool SetPawnOwnNames(Pawn? pawn, Map? map, IEnumerable<string>? names)` — stores normalized names in the pawn's own list for the map, creating the own override when needed; false when unavailable or no-op.
- `public static bool ClearPawnOwnNames(Pawn? pawn, Map? map)` — empties the own list while keeping the own override; false when unavailable, no own override exists or already empty.
- `public static bool SetPawnEnabledOverride(Pawn? pawn, Map? map, bool enabled)` — sets the per-map enabled override on/off, creating the own override block when needed; false when unavailable or no-op.
- `public static bool ClearPawnEnabledOverride(Pawn? pawn, Map? map)` — clears the enabled override back to inherit while keeping the own list; false when unavailable, no override exists or already inherits.
- `public static bool ResetPawnOverridesOnMap(Pawn? pawn, Map? map)` — resets the pawn's list and enabled override for one map; false if none/unavailable.
- `public static bool ResetPawnOverrides(Pawn? pawn)` — resets every override of one pawn across maps; false if none/unavailable.
- `public static int ResetAllOverrides()` — resets all map and pawn overrides to the shared default; returns the number of cleared records (0 when unavailable/none).
- `public static int ResetAllPawnOverrides()` — resets every pawn override on every map; returns count cleared.
- `public static int ResetAllMapOverrides()` — resets every per-map override block; returns count cleared.
- `public static int ResetAllPawnOverridesOnMap(Map? map)` — resets every pawn override tied to one map; returns count cleared.

DTOs / enum (read-only copies; setters are `internal`):

- `SafeZoneLayer`: `GlobalSharedDefault = 0`, `MapOverride = 1`, `PawnOwnOverride = 2`.
- `SafeZoneEntry`: `Name` (string), `Source` (`SafeZoneLayer`).
- `SafeZonePawnState`: `Source` (`SafeZoneLayer`), `Enabled` (bool), `HasOwnOverride` (bool), `HasMapOverride` (bool), `HasRestoreMemory` (bool), `Entries` (`List<SafeZoneEntry>`), `OwnNames` (`List<string>`).
- `SafeZoneMapState`: `Source` (`SafeZoneLayer`), `Enabled` (bool), `HasMapOverride` (bool), `Names` (`List<string>`).

Semantics: every method is a **no-throw boundary** (`Execute` catches exceptions, logs once and returns the safe fallback: null/false/0/empty list). Successful state-changing calls raise `SafeZoneApi.SafeZoneChanged` (`Action<SafeZoneChangedEventArgs>?`; `Pawn`/`Map` when known, empty `OldKey`/`NewKey`, `Score` 0, `Fallback`/`Restored` false) and notify `SafeZoneTriggers.Notify(SafeZoneTrigger.Manual, map)`. Consumers may subscribe to `Abysmal.Security.Services.SafeZoneApi.SafeZoneChanged` to refresh their view.

How Ordered Work consumes it: **soft adapter only** — reflection or guarded assembly load of the `Abysmal.Security` assembly when it is loaded; **NEVER a compile-time reference from Ordered Work to Security**. Hide/disable the per-pawn safe-zone actions when `IsAvailable` is false (Security absent or the safe-zone module switched off). While available, Security is the authoritative owner (preference). Ordered Work-side labels for the consuming view stay in Ordered Work (or hide), because Security's keys exist only when Security is loaded. Reflection strings are allowed only inside the adapter and must be documented.

## 3. What Ordered Work must REMOVE in E5 (`odd/tasks/safe-zone-e2-plan.md` §2 footprint)

- `AbysmalOrderedWorkGameComponent.cs:23-27,250-252,267-269,290-293,321-325,647,724,732-739`: save fields `safeZoneNames`, `safeZoneDefaultEnabled`, `safeZoneMapOverrides`, `entries`.
- `PawnWorkOrder.cs:43-46,97-98,115-116,165-166,181-182`: `safeZoneMapLists`, `safeZoneRestore`.
- `PolicyModels.cs:99-186,382-462`: safe models (`PawnSafeZoneList`, `PawnSafeZoneMemory`, `SafeZoneMapOverride`) + normalizers.
- `SafeZoneStore.cs` (whole file), `SafeZoneService*.cs` (`.cs`, `.Lifecycle.cs`, `.Resolution.cs`), `SafeZoneApi.cs`.
- Safe-zone parts of `ZoneAssignmentService*.cs`, `ZoneFeatureRules`, `SaveCleanupRules`, `GlobalConfigSnapshot`, `GlobalConfigService`, `SaveCleanupService`.
- `AbysmalOrderedWorkSettings.cs:61-68,160-207,264-271,374-381,410-414`: safe-zone fields/weights/toggles; `AbysmalOrderedWorkLogCategory.cs:20-27,62-70`: safe log entries.
- UI: `Dialog_ZoneManager.SafeZones.cs`, `Dialog_WorkControlDetails.Zone.Safe.cs` (replaced by the soft adapter per-pawn view), safe-zone parts of `Dialog_ZoneManager.MapActions.cs` and safe hooks in `Dialog_ZoneManager.List.cs` / `Dialog_WorkControlDetails.Zone.Normal.cs`.
- Ordered Work's safe-zone localization keys, safe-zone tests and safe-zone docs.
- **KEEP** normal zones, hunting, jobs, equipment and schedules untouched.

## 4. Clean break (owner decision 2)

No migration reader. Ordered Work stops reading/writing its safe-zone save fields; existing Ordered Work safe-zone config (lists, per-map/per-pawn overrides, restore memories, `GlobalConfigSnapshot` safe fields) is **not carried over**. Bump Ordered Work's save/schema handling as its own conventions require and record the bump in the Ordered Work task doc.

## 5. Verification requirements (Ordered Work repo)

- Ordered Work's own verify script/tests are green.
- Zero remaining safe-zone tests and zero remaining Ordered Work safe-zone localization keys.
- No `Abysmal683.AbysmalSecurity` / `Abysmal.Security` packageId or assembly tokens in Ordered Work code except inside the documented soft adapter (reflection strings only there).
- Normal zones and hunting behavior unaffected (covering tests/evidence).
- Record commit evidence in the Ordered Work task doc.

## 6. Pointers and boundaries

- Ordered Work-side work starts from an Ordered Work task document created in that repo's `odd/tasks` on its own branch.
- The Security repo must NOT be changed by E5; report any API gap back to Security instead of referencing Security internals.
- After E5, E7 verifies both mods standalone.
