using System;
using System.Collections.Generic;
using Abysmal.Framework.UI.Layout;
using Abysmal.Security.Core;
using UnityEngine;
using Verse;

namespace Abysmal.Security.UI
{
    /// <summary>
    /// Picker dialog for the safe-zone map link/scope control: map link toggle plus
    /// the two-phase reset actions (everything, pawns, pawn overrides on this map,
    /// map overrides). Each reset is disabled while its layer has nothing to reset.
    /// </summary>
    internal sealed class Dialog_SafeZoneScopePicker : Window
    {
        private const float ResetConfirmSeconds = 5f;
        private const float ActionRowHeight = UiSpacing.ControlHeight;
        private const float WindowMargin = 18f;

        private readonly List<SafeZoneScopeMenuEntry> actions = new List<SafeZoneScopeMenuEntry>();
        private readonly bool hasMap;
        private readonly Action<SafeZoneScopeMenuEntryKind> onAction;
        private SafeZoneScopeMenuEntryKind? armedReset;
        private float armedUntil;
        private bool initialSizeComputed;
        private Vector2 computedInitialSize;

        public Dialog_SafeZoneScopePicker(List<SafeZoneScopeMenuEntry> entries, bool hasMap,
            Action<SafeZoneScopeMenuEntryKind> onAction)
        {
            this.hasMap = hasMap;
            this.onAction = onAction;
            if (entries != null)
            {
                for (int i = 0; i < entries.Count; i++)
                {
                    SafeZoneScopeMenuEntry entry = entries[i];
                    if (entry != null) { actions.Add(entry); }
                }
            }
            doCloseX = true;
            doCloseButton = false;
            resizeable = false;
            draggable = true;
            absorbInputAroundWindow = true;
            closeOnClickedOutside = false;
            closeOnCancel = true;
            doWindowBackground = true;
            drawShadow = true;
        }

        public override Vector2 InitialSize
        {
            get
            {
                if (!initialSizeComputed)
                {
                    initialSizeComputed = true;
                    float maxLabel = SafeZoneUi.MeasureTextWidth(Title());
                    for (int i = 0; i < actions.Count; i++)
                    {
                        maxLabel = Math.Max(maxLabel, SafeZoneUi.MeasureTextWidth(ActionLabel(actions[i], false)));
                        maxLabel = Math.Max(maxLabel, SafeZoneUi.MeasureTextWidth(ActionLabel(actions[i], true)));
                    }
                    float contentWidth = maxLabel + UiSpacing.EllipsisSlack + UiSpacing.EllipsisPadding + UiSpacing.Small * 4f;
                    float width = SafeZoneUi.ClampWindowWidth(contentWidth + SafeZoneUi.BodyPadding * 2f, 0f, Verse.UI.screenWidth, SafeZoneUi.ScreenMargin);
                    float actionsHeight = actions.Count <= 0 ? 0f
                        : actions.Count * ActionRowHeight + (actions.Count - 1) * UiSpacing.Pad;
                    float height = SafeZoneUi.HeaderHeight + SafeZoneUi.BodyPadding * 2f + actionsHeight + WindowMargin * 2f;
                    height = SafeZoneUi.ClampWindowHeight(height, 0f, Verse.UI.screenHeight, SafeZoneUi.ScreenMargin);
                    computedInitialSize = new Vector2(width, height);
                }
                return computedInitialSize;
            }
        }

        public override void DoWindowContents(Rect inRect)
        {
            if (armedReset.HasValue && Time.realtimeSinceStartup >= armedUntil) { armedReset = null; }
            Text.Font = GameFont.Small;
            SafeZoneUi.DrawFrame(inRect, Title(), null, out Rect content);
            UiRows rows = new UiRows(content, ActionRowHeight, UiSpacing.Pad);
            for (int i = 0; i < actions.Count; i++)
            {
                SafeZoneScopeMenuEntry entry = actions[i];
                Rect row = rows.Next();
                bool armed = armedReset.HasValue && armedReset.Value == entry.Kind;
                string label = ActionLabel(entry, armed);
                string? tooltip = ActionTooltip(entry, armed);
                Color? tint = entry.Kind == SafeZoneScopeMenuEntryKind.ToggleOverride
                    ? (entry.Selected ? UiColors.SelectionGreen : (Color?)null)
                    : (armed ? UiColors.ConfirmDanger : (Color?)null);
                if (SafeZoneUi.ButtonEllipsis(row, label, entry.Enabled, tooltip, tint))
                {
                    HandleActionClick(entry);
                    return;
                }
            }
        }

        private void HandleActionClick(SafeZoneScopeMenuEntry entry)
        {
            if (!entry.Enabled) { return; }
            switch (entry.Kind)
            {
                case SafeZoneScopeMenuEntryKind.ToggleOverride:
                    onAction?.Invoke(entry.Kind);
                    Close();
                    return;
                case SafeZoneScopeMenuEntryKind.ResetAllOverrides:
                case SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides:
                case SafeZoneScopeMenuEntryKind.ResetAllMapOverrides:
                case SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap:
                    if (armedReset.HasValue && armedReset.Value == entry.Kind
                        && Time.realtimeSinceStartup < armedUntil)
                    {
                        armedReset = null;
                        onAction?.Invoke(entry.Kind);
                        Close();
                        return;
                    }
                    armedReset = entry.Kind;
                    armedUntil = Time.realtimeSinceStartup + ResetConfirmSeconds;
                    return;
            }
        }

        private string ActionLabel(SafeZoneScopeMenuEntry entry, bool armed)
        {
            switch (entry.Kind)
            {
                case SafeZoneScopeMenuEntryKind.ToggleOverride:
                    if (!hasMap) { return T("Abysmal.Security.Zone.Manager.ScopeNoMapOption", "No map selected"); }
                    return entry.Selected
                        ? T("Abysmal.Security.Zone.Manager.ScopeDisableOverride", "Link this map to shared config")
                        : T("Abysmal.Security.Zone.Manager.ScopeEnableOverride", "Unlink this map (unique for this map)");
                case SafeZoneScopeMenuEntryKind.ResetAllOverrides:
                    return TwoPhaseLabel(armed, "Abysmal.Security.Zone.Manager.SafeZonesResetAll", "Reset everything",
                        "Abysmal.Security.Zone.Manager.SafeZonesResetAllConfirm", "Confirm reset everything");
                case SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides:
                    return TwoPhaseLabel(armed, "Abysmal.Security.Zone.Manager.SafeZonesResetPawns", "Reset all pawn overrides",
                        "Abysmal.Security.Zone.Manager.SafeZonesResetPawnsConfirm", "Confirm reset all pawn overrides");
                case SafeZoneScopeMenuEntryKind.ResetAllMapOverrides:
                    return TwoPhaseLabel(armed, "Abysmal.Security.Zone.Manager.SafeZonesResetMaps", "Reset all map overrides",
                        "Abysmal.Security.Zone.Manager.SafeZonesResetMapsConfirm", "Confirm reset all map overrides");
                case SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap:
                    return TwoPhaseLabel(armed, "Abysmal.Security.Zone.Manager.SafeZonesResetPawnMap", "Reset pawn overrides on this map",
                        "Abysmal.Security.Zone.Manager.SafeZonesResetPawnMapConfirm", "Confirm reset pawn overrides on this map");
                default:
                    return "";
            }
        }

        private static string? ActionTooltip(SafeZoneScopeMenuEntry entry, bool armed)
        {
            switch (entry.Kind)
            {
                case SafeZoneScopeMenuEntryKind.ResetAllOverrides:
                    return ResetTooltip(entry, armed, "Abysmal.Security.Zone.Manager.SafeZonesResetAllArmed",
                        "Click the same reset option again within 5 seconds to reset all map and pawn overrides.");
                case SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides:
                    return ResetTooltip(entry, armed, "Abysmal.Security.Zone.Manager.SafeZonesResetPawnsArmed",
                        "Click the same reset option again within 5 seconds to reset all pawn overrides on every map.");
                case SafeZoneScopeMenuEntryKind.ResetAllMapOverrides:
                    return ResetTooltip(entry, armed, "Abysmal.Security.Zone.Manager.SafeZonesResetMapsArmed",
                        "Click the same reset option again within 5 seconds to reset all map overrides.");
                case SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap:
                    return ResetTooltip(entry, armed, "Abysmal.Security.Zone.Manager.SafeZonesResetPawnMapArmed",
                        "Click the same reset option again within 5 seconds to reset every pawn's overrides on this map.");
                default:
                    return null;
            }
        }

        private static string TwoPhaseLabel(bool armed, string key, string fallback, string confirmKey, string confirmFallback)
        {
            return armed ? T(confirmKey, confirmFallback) : T(key, fallback);
        }

        private static string? ResetTooltip(SafeZoneScopeMenuEntry entry, bool armed, string armedKey, string armedFallback)
        {
            if (!entry.Enabled) { return T("Abysmal.Security.Zone.Manager.ScopeResetDisabledTip", "There is nothing to reset."); }
            return armed ? T(armedKey, armedFallback)
                : T("Abysmal.Security.Zone.Manager.ScopePickerResetTip", "Requires a second click within 5 seconds to confirm.");
        }

        private static string Title() => T("Abysmal.Security.Zone.Manager.ScopePickerTitle", "Safe zone scope");

        private static string T(string key, string fallback)
        {
            return AbysmalSecurityText.T(key, fallback);
        }
    }
}
