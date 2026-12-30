using System;
using System.Collections.Generic;

namespace Abysmal.Security.Core
{
    public static partial class SafeZoneRules
    {
        /// <summary>
        /// R47 S73 linked maps scope: editing an unlinked map (active map override)
        /// writes its isolated block; a linked map (no override) edits the shared
        /// global default for every linked map. Any map can be unlinked.
        /// </summary>
        public static SafeZoneEditScope ResolveEditScope(bool isUniqueMap)
        {
            return isUniqueMap ? SafeZoneEditScope.MapOverride
                : SafeZoneEditScope.GlobalDefault;
        }

        /// <summary>
        /// R47 S73: the enable-safe-zones switch follows the same scope as list
        /// edits: a linked map edits the shared global default; an unlinked map
        /// edits its isolated enabled default.
        /// </summary>
        public static SafeZoneEditScope ResolveEnabledSwitchScope(bool isUniqueMap)
        {
            return ResolveEditScope(isUniqueMap);
        }

        /// <summary>
        /// R39/R40 S59: follow-map-view toggle. Only moves the game view when the
        /// toggle is on, a valid panel map is selected and it is not already the
        /// current map; off or no panel map never moves the view.
        /// </summary>
        public static bool ShouldFollowMapView(bool followEnabled,
            int currentMapUniqueId, int selectedMapUniqueId, bool hasSelectedMap)
        {
            return followEnabled && hasSelectedMap && selectedMapUniqueId >= 0
                && currentMapUniqueId != selectedMapUniqueId;
        }

        /// <summary>
        /// R47 S73: any concrete map can link/unlink its own override.
        /// </summary>
        public static bool CanToggleMapOverride(bool hasMap)
        {
            return hasMap;
        }

        /// <summary>
        /// R43 S62 / R47 S73: unified link/override control state. A map with an
        /// active override (unlinked) shows the unique state; a linked map shows
        /// the shared state; no map is unavailable.
        /// </summary>
        public static SafeZoneScopeControlState ResolveScopeControlState(bool hasMap,
            bool hasMapOverride)
        {
            if (!hasMap)
            {
                return SafeZoneScopeControlState.Unavailable;
            }
            // E1b: UseMapOverride lives in SafeZoneRules.Effective.cs; E1c restores
            // UseMapOverride(hasMapOverride), which is identity.
            return hasMapOverride
                ? SafeZoneScopeControlState.Override
                : SafeZoneScopeControlState.Inherits;
        }

        /// <summary>
        /// R43 S62: label text for the unified control. Inheriting shows the shared
        /// label; override shows the own/override label.
        /// </summary>
        public static string ScopeControlLabel(SafeZoneScopeControlState state,
            string? sharedLabel, string? overrideLabel, string? unavailableLabel)
        {
            switch (state)
            {
                case SafeZoneScopeControlState.Override:
                    return (overrideLabel ?? "").Trim();
                case SafeZoneScopeControlState.Inherits:
                    return (sharedLabel ?? "").Trim();
                default:
                    return (unavailableLabel ?? "").Trim();
            }
        }

        /// <summary>
        /// R43 S62/R44 S64/R47 S74: deterministic scope picker entries: map link
        /// toggle and the two-phase reset actions (all overrides, pawns only, pawn
        /// overrides on this map, maps only). There is no source-map heir list;
        /// each reset is enabled only while its layer has something to reset.
        /// </summary>
        public static List<SafeZoneScopeMenuEntry> BuildScopeMenuEntries(
            SafeZoneScopeControlState state, bool canToggleOverride,
            bool hasAnyMapOverrides, bool hasAnyPawnOverrides,
            bool hasMapPawnOverrides = false)
        {
            List<SafeZoneScopeMenuEntry> result = new List<SafeZoneScopeMenuEntry>
            {
                new SafeZoneScopeMenuEntry
                {
                    Kind = SafeZoneScopeMenuEntryKind.ToggleOverride,
                    Enabled = canToggleOverride,
                    Selected = state == SafeZoneScopeControlState.Override
                }
            };
            result.Add(new SafeZoneScopeMenuEntry
            {
                Kind = SafeZoneScopeMenuEntryKind.ResetAllOverrides,
                Enabled = hasAnyMapOverrides || hasAnyPawnOverrides
            });
            result.Add(new SafeZoneScopeMenuEntry
            {
                Kind = SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides,
                Enabled = hasAnyPawnOverrides
            });
            result.Add(new SafeZoneScopeMenuEntry
            {
                Kind = SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap,
                Enabled = hasMapPawnOverrides
            });
            result.Add(new SafeZoneScopeMenuEntry
            {
                Kind = SafeZoneScopeMenuEntryKind.ResetAllMapOverrides,
                Enabled = hasAnyMapOverrides
            });
            return result;
        }

        /// <summary>
        /// R48 S79: switch state of a pawn's per-map safe-zone own override (on =
        /// the pawn has its own safe-zone block for this map; no map is always off).
        /// </summary>
        public static bool ResolvePawnSafeZoneOwnSwitch(bool hasMap,
            bool hasPawnMapOverride)
        {
            return hasMap && hasPawnMapOverride;
        }

        /// <summary>R48 S79: next list mode when the pawn safe-zone own switch is toggled.</summary>
        public static SafeZoneMode TogglePawnSafeZoneMode(bool isOwn)
        {
            return isOwn ? SafeZoneMode.Inherit : SafeZoneMode.Own;
        }

        /// <summary>
        /// R48 S79: switch state of a pawn's per-map normal-zone override (on = a
        /// unique per-map override; off = linked to the pawn's shared normal zone).
        /// </summary>
        public static bool ResolveNormalZoneOverrideSwitch(bool hasMap, bool isLinked)
        {
            return hasMap && !isLinked;
        }

        /// <summary>
        /// R48 S79: label of a two-state switch child row: the localized format
        /// receives the localized On/Off token (for example "Own override: On").
        /// </summary>
        public static string FormatSwitchLabel(string? format, bool isOn,
            string? onLabel, string? offLabel)
        {
            string state = isOn ? (onLabel ?? "").Trim() : (offLabel ?? "").Trim();
            string pattern = format ?? "";
            if (pattern.Contains("{0}"))
            {
                return string.Format(
                    System.Globalization.CultureInfo.InvariantCulture, pattern, state);
            }
            return pattern.Length > 0 ? pattern + " " + state : state;
        }
    }
}
