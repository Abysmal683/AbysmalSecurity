using System.Collections.Generic;
using Abysmal.Framework.UI.Layout;
using Abysmal.Security.Services;
using Abysmal.Security.UI;
using RimWorld;
using UnityEngine;
using Verse;

namespace Abysmal.Security
{
    public partial class AbysmalSecurityMod
    {
        private readonly HashSet<string> collapsedSettingsSections = new HashSet<string>();
        private Vector2 settingsScroll;
        private float settingsContentHeight;

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Widgets.DrawBoxSolid(inRect, UiColors.PanelBody);
            Rect body = inRect.ContractedBy(16f);
            float contentHeight = Mathf.Max(body.height, settingsContentHeight);
            Vector2 scroll = settingsScroll;
            UiScrollPane.Draw(body, ref scroll, contentHeight, this, delegate(Rect view)
            {
                Listing_Standard list = new Listing_Standard { maxOneColumn = true };
                list.Begin(view);
                DrawSafeZoneSettings(list);
                list.End();
                settingsContentHeight = list.CurHeight + 96f;
            });
            settingsScroll = scroll;
        }

        private static string ConfigText(string key, string fallback) => AbysmalSecurityText.T(key, fallback);

        private bool DrawSettingsSection(Listing_Standard list, string key, string title)
        {
            bool expanded = !collapsedSettingsSections.Contains(key);
            bool next = SafeZoneUi.SectionHeader(list, title, expanded);
            if (next != expanded)
            {
                if (next) { collapsedSettingsSections.Remove(key); }
                else { collapsedSettingsSections.Add(key); }
            }
            return next;
        }

        private void DrawSafeZoneSettings(Listing_Standard list)
        {
            bool previousZoneSystem = Settings.zoneSystemEnabled;
            bool previousSafeZoneModule = Settings.safeZoneModuleEnabled;
            SafeZoneUi.CheckboxRow(list, ConfigText("Abysmal.Security.Config.General.ZoneSystemEnabled", "Enable zones system"),
                ref Settings.zoneSystemEnabled,
                ConfigText("Abysmal.Security.Config.General.ZoneSystemEnabledTip", "Off: suspends normal and safe zones, hides zone UI entry points, columns and modules and releases managed restrictions without deleting stored zones, bindings or safe-zone config."));
            if (Settings.zoneSystemEnabled != previousZoneSystem) { ApplyZoneFeatureTransitions(previousZoneSystem, previousSafeZoneModule); }
            list.Gap(UiSpacing.RowPadding);
            if (!Settings.zoneSystemEnabled)
            {
                list.Label(ConfigText("Abysmal.Security.Config.General.ZoneSystemInactive", "Zones system is disabled. Normal and safe-zone behavior is suspended and zone UI is hidden; stored zones, bindings and safe-zone config stay saved."));
                list.Gap(UiSpacing.MediumLarge);
                return;
            }
            SafeZoneUi.CheckboxRow(list, ConfigText("Abysmal.Security.Config.General.SafeZoneModuleEnabled", "Enable safe zones"),
                ref Settings.safeZoneModuleEnabled,
                ConfigText("Abysmal.Security.Config.General.SafeZoneModuleEnabledTip", "Off: normal zones stay active; safe-zone UI, evaluation, triggers and application are suspended and active safe assignments return to their remembered area or normal zone. Stored safe-zone config and lists stay saved."));
            if (Settings.safeZoneModuleEnabled != previousSafeZoneModule) { ApplyZoneFeatureTransitions(previousZoneSystem, previousSafeZoneModule); }
            list.Gap(UiSpacing.RowPadding);
            if (DrawSettingsSection(list, "safezones", ConfigText("Abysmal.Security.Config.General.SafeZoneSection", "Safe zones")))
            {
                if (!Settings.safeZoneModuleEnabled)
                {
                    list.Label(ConfigText("Abysmal.Security.Config.General.SafeZoneInactive", "Safe zones are disabled. Normal zones stay active; safe-zone UI and evaluation are paused and active safe assignments are released. Stored safe-zone config and lists stay saved."));
                }
                else
                {
                    DrawSafeZoneBody(list);
                }
            }
            list.Gap(UiSpacing.MediumLarge);
            if (DrawSettingsSection(list, "diagnostics", ConfigText("Abysmal.Security.Config.General.DiagnosticsSection", "Diagnostics")))
            {
                SafeZoneUi.CheckboxRow(list, ConfigText("Abysmal.Security.Config.General.LogSafeZone", "Safe zones"), ref Settings.logSafeZones);
                SafeZoneUi.CheckboxRow(list, ConfigText("Abysmal.Security.Config.General.LogSafeZoneVerbose", "Safe-zone verbose diagnostics"),
                    ref Settings.logSafeZoneVerbose,
                    ConfigText("Abysmal.Security.Config.General.LogSafeZoneVerboseTip", "Logs detailed per-pawn safe-zone diagnostics to Player.log; enable only while diagnosing."));
            }
            list.Gap(UiSpacing.MediumLarge);
        }

        private static void DrawSafeZoneBody(Listing_Standard list)
        {
            bool safeZonesEnabled = SafeZoneStore.CopyDefaultEnabled();
            bool previousSafeZonesEnabled = safeZonesEnabled;
            SafeZoneUi.CheckboxRow(list, ConfigText("Abysmal.Security.Config.General.SafeZonesEnabled", "Enable safe zones (inheriting default)"),
                ref safeZonesEnabled,
                ConfigText("Abysmal.Security.Config.General.SafeZonesEnabledTip", "Inheriting default for new and current pawns without an explicit per-map or per-pawn override. Off: inheriting pawns pause safe-zone evaluations, triggers and restores without deleting the zone lists. Pawns with an explicit Enabled/Disabled override keep their choice."));
            if (safeZonesEnabled != previousSafeZonesEnabled)
            {
                SafeZoneStore.SaveDefaultEnabled(safeZonesEnabled);
                SafeZoneTriggers.Notify(SafeZoneTrigger.Manual, null);
            }
            list.Gap(UiSpacing.RowPadding);
            if (SafeZoneUi.ButtonEllipsis(list.GetRect(UiSpacing.ControlHeight), ConfigText("Abysmal.Security.Config.General.SafeZonesOpen", "Open safe-zone manager"),
                AbysmalSecurityMod.SafeZoneUiEnabled,
                ConfigText("Abysmal.Security.Config.General.SafeZonesOpenTip", "Open the safe-zone manager dialog to edit the shared safe-zone list, per-map overrides and the enabled default.")))
            {
                Find.WindowStack.Add(new Dialog_SafeZoneManager());
            }
            list.Gap(UiSpacing.RowPadding);
            list.Label(ConfigText("Abysmal.Security.Config.General.SafeZoneWeightsInfo", "Weights are normalized into a 0..1 safety score (0..100 each)."));
            WeightSliders(list);
        }

        private static void WeightSliders(Listing_Standard list)
        {
            SafeZoneUi.WeightSlider(list, ref Settings.safeZoneDangerWeight,
                SafeZoneUi.Format1(ConfigText("Abysmal.Security.Config.General.SafeZoneDangerWeight", "Danger weight: {0}"), Settings.safeZoneDangerWeight),
                ConfigText("Abysmal.Security.Config.General.SafeZoneDangerWeightTip", "Weight of hostile enemies and manhunters near or inside the zone."));
            SafeZoneUi.WeightSlider(list, ref Settings.safeZoneTemperatureWeight,
                SafeZoneUi.Format1(ConfigText("Abysmal.Security.Config.General.SafeZoneTemperatureWeight", "Temperature weight: {0}"), Settings.safeZoneTemperatureWeight),
                ConfigText("Abysmal.Security.Config.General.SafeZoneTemperatureWeightTip", "Weight of the zone temperature compared with the pawn's comfort range."));
            SafeZoneUi.WeightSlider(list, ref Settings.safeZoneEnvironmentWeight,
                SafeZoneUi.Format1(ConfigText("Abysmal.Security.Config.General.SafeZoneEnvironmentWeight", "Environment weight: {0}"), Settings.safeZoneEnvironmentWeight),
                ConfigText("Abysmal.Security.Config.General.SafeZoneEnvironmentWeightTip", "Weight of roof cover, light and walkable terrain in the zone."));
            SafeZoneUi.WeightSlider(list, ref Settings.safeZoneComfortWeight,
                SafeZoneUi.Format1(ConfigText("Abysmal.Security.Config.General.SafeZoneComfortWeight", "Comfort weight: {0}"), Settings.safeZoneComfortWeight),
                ConfigText("Abysmal.Security.Config.General.SafeZoneComfortWeightTip", "Weight of area size and contents (buildings, beds, items and food)."));
            SafeZoneUi.WeightSlider(list, ref Settings.safeZoneDistanceWeight,
                SafeZoneUi.Format1(ConfigText("Abysmal.Security.Config.General.SafeZoneDistanceWeight", "Distance weight: {0}"), Settings.safeZoneDistanceWeight),
                ConfigText("Abysmal.Security.Config.General.SafeZoneDistanceWeightTip", "Weight of the distance between the pawn and the zone."));
        }

        private static void ApplyZoneFeatureTransitions(bool previousZoneSystem, bool previousSafeZoneModule)
        {
            bool zoneNow = Settings.zoneSystemEnabled;
            bool safeModuleNow = Settings.safeZoneModuleEnabled;
            if (previousZoneSystem == zoneNow && previousSafeZoneModule == safeModuleNow) { return; }
            ApplySafeZoneModuleSwitch(safeModuleNow);
            SafeZoneService.ReconcileFeatureState();
            if (AbysmalSecuritySettings.SafeZoneFeatureEnabled) { SafeZoneTriggers.Notify(SafeZoneTrigger.Manual, null); }
        }
    }
}
