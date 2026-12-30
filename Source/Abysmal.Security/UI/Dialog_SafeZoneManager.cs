using System;
using System.Collections.Generic;
using Abysmal.Framework.UI.Layout;
using Abysmal.Security.Core;
using Abysmal.Security.Services;
using RimWorld;
using UnityEngine;
using Verse;

namespace Abysmal.Security.UI
{
    /// <summary>
    /// Safe-zone manager: edits the shared safe-zone list and enabled default,
    /// per-map overrides (link/unlink and scope resets), and opens the candidate
    /// and scope pickers. No normal-zone list, actions or assignment UI lives here.
    /// </summary>
    internal sealed class Dialog_SafeZoneManager : Window
    {
        private const float DialogWidth = 560f;
        private const float DialogHeight = 300f;
        private const float SafeZoneHeaderHeight = 22f;
        private const float SafeZoneRowHeight = 20f;
        private const float SafeZoneRowGap = 1f;
        private const float SafeZoneTitleMinWidth = 56f;
        private const float SafeZoneAddMaxRatio = 0.24f;
        private const float SafeZoneSwitchMaxRatio = 0.36f;
        private const int SafeZoneRows = 5;
        private const float MapSelectorMinWidth = 120f;

        private readonly UiDragState safeZoneDrag = new UiDragState("safe-zone");
        private Map? selectedMap;
        private bool followMapView;
        private List<string> safeZoneNames = new List<string>();
        private int safeZoneStoreVersion = -1;
        private int safeZoneMapId = -1;
        private bool safeZoneLoaded;
        private bool blockWindowDrag;

        public Dialog_SafeZoneManager(Map? map = null)
        {
            selectedMap = map ?? Find.CurrentMap;
            doCloseX = true;
            doCloseButton = false;
            resizeable = true;
            draggable = true;
            closeOnCancel = true;
            doWindowBackground = true;
            drawShadow = true;
            absorbInputAroundWindow = false;
            closeOnClickedOutside = false;
            forcePause = false;
            preventCameraMotion = false;
            focusWhenOpened = false;
        }

        public override Vector2 InitialSize
        {
            get
            {
                float width = SafeZoneUi.ClampWindowWidth(DialogWidth, 0f, Verse.UI.screenWidth, SafeZoneUi.ScreenMargin);
                float height = SafeZoneUi.ClampWindowHeight(DialogHeight, 0f, Verse.UI.screenHeight, SafeZoneUi.ScreenMargin);
                return new Vector2(width, height);
            }
        }

        public override void PreOpen()
        {
            base.PreOpen();
            GUI.FocusControl(null);
        }

        public override void DoWindowContents(Rect inRect)
        {
            blockWindowDrag = safeZoneDrag.IsAny;
            Text.Font = GameFont.Small;
            string title = T("Abysmal.Security.Zone.Manager.Title", "Zone Manager");
            SafeZoneUi.DrawFrame(inRect, title, null, out Rect content);
            UiRows rows = new UiRows(content, UiSpacing.ControlHeight, UiSpacing.RowGap);
            DrawMapRow(rows.Next());
            List<string> entries = EnsureSafeZoneEntries(selectedMap);
            bool showSafeZones = AbysmalSecurityMod.SafeZoneUiEnabled;
            float safeZoneHeight = SafeZoneSectionHeightFor(entries.Count, showSafeZones);
            Rect safeZoneRect = new Rect(content.x, rows.Remaining.y, content.width, Mathf.Max(rows.Remaining.height, safeZoneHeight));
            if (showSafeZones) { DrawSafeZoneSection(safeZoneRect, entries, selectedMap); }
            draggable = !blockWindowDrag;
        }

        private void DrawMapRow(Rect mapRow)
        {
            string mapLabel = T("Abysmal.Security.Common.Map", "Map");
            float mapLabelWidth = UiSpacing.FitLabelWidth(Text.CalcSize(mapLabel).x, Mathf.Max(0f, mapRow.width * 0.35f));
            SafeZoneUi.DrawRowText(new Rect(mapRow.x, mapRow.y, mapLabelWidth, mapRow.height), mapLabel);
            string followOnOff = followMapView
                ? T("Abysmal.Security.Zone.Manager.SafeZonesSwitchOn", "On")
                : T("Abysmal.Security.Zone.Manager.SafeZonesSwitchOff", "Off");
            string followLabel = SafeZoneUi.Format1(T("Abysmal.Security.Zone.Manager.FollowMapLabel", "Follow map view: {0}"), followOnOff);
            float available = Mathf.Max(0f, mapRow.width - mapLabelWidth - UiSpacing.Pad * 3f - MapSelectorMinWidth);
            float followWidth = Mathf.Min(UiSpacing.FitLabelWidth(Text.CalcSize(followLabel).x, mapRow.width), available);
            Rect followRect = new Rect(mapRow.xMax - followWidth, mapRow.y, followWidth, mapRow.height);
            float mapButtonWidth = Mathf.Max(0f, mapRow.width - mapLabelWidth - UiSpacing.Pad * 3f - followWidth);
            Rect mapButton = new Rect(mapRow.x + mapLabelWidth + UiSpacing.Pad, mapRow.y, mapButtonWidth, mapRow.height);
            if (SafeZoneUi.ButtonEllipsis(mapButton, SafeZoneUiText.MapLabel(selectedMap),
                Find.Maps != null && Find.Maps.Count > 0,
                T("Abysmal.Security.Zone.SelectMapTip", "Choose the map whose zones you want to manage.")))
            {
                ShowMapMenu();
            }
            if (SafeZoneUi.ButtonEllipsis(followRect, followLabel, true,
                T("Abysmal.Security.Zone.Manager.FollowMapTip", "When on, selecting another map in this panel moves the game view/camera to that map. Turning it on jumps to the currently selected panel map when it is not already the current map. Off leaves the camera untouched."),
                followMapView ? UiColors.SelectionGreen : (Color?)null))
            {
                followMapView = !followMapView;
                FollowSelectedMapIfNeeded();
            }
        }

        private void ShowMapMenu()
        {
            List<FloatMenuOption> options = new List<FloatMenuOption>();
            if (Find.Maps != null)
            {
                foreach (Map map in Find.Maps)
                {
                    Map captured = map;
                    string label = SafeZoneUiText.MapLabel(captured);
                    options.Add(new FloatMenuOption(label, delegate
                    {
                        selectedMap = captured;
                        safeZoneLoaded = false;
                        safeZoneDrag.Cancel();
                        FollowSelectedMapIfNeeded();
                    }));
                }
            }
            Find.WindowStack.Add(new FloatMenu(options));
        }

        private void FollowSelectedMapIfNeeded()
        {
            Map? map = selectedMap;
            if (map == null) { return; }
            int currentId = Find.CurrentMap != null ? Find.CurrentMap.uniqueID : SafeZoneRules.UnsetMapUniqueId;
            if (!SafeZoneRules.ShouldFollowMapView(followMapView, currentId, map.uniqueID, true)) { return; }
            if (!map.Disposed) { CameraJumper.TryJump(map.Center, map); }
        }

        private static float SafeZoneSectionHeightFor(int entryCount, bool safeZoneVisible)
        {
            if (!safeZoneVisible) { return 0f; }
            int rows = entryCount < 0 ? 0 : (entryCount > SafeZoneRows ? SafeZoneRows : entryCount);
            return UiSpacing.Pad * 2f + SafeZoneHeaderHeight + rows * (SafeZoneRowHeight + SafeZoneRowGap);
        }

        private List<string> EnsureSafeZoneEntries(Map? map)
        {
            int version = SafeZoneStore.Version;
            int mapId = map != null ? map.uniqueID : SafeZoneRules.UnsetMapUniqueId;
            if (!safeZoneLoaded || safeZoneStoreVersion != version || safeZoneMapId != mapId)
            {
                safeZoneLoaded = true;
                safeZoneStoreVersion = version;
                safeZoneMapId = mapId;
                safeZoneDrag.Cancel();
                safeZoneNames = SafeZoneStore.CopyEffectiveMapNames(mapId);
            }
            return safeZoneNames;
        }

        private void DrawSafeZoneSection(Rect rect, List<string> entries, Map? map)
        {
            if (rect.height <= 0f || !AbysmalSecurityMod.SafeZoneUiEnabled) { return; }
            Widgets.DrawBoxSolid(rect, UiColors.PanelBody);
            UiBorder.Draw(rect);
            Rect inner = UiInset.All(rect, UiSpacing.Pad);
            int mapId = map != null ? map.uniqueID : SafeZoneRules.UnsetMapUniqueId;
            bool hasMap = map != null;
            bool isUnique = hasMap && SafeZoneStore.HasMapOverride(mapId);
            SafeZoneEditScope scope = hasMap ? SafeZoneRules.ResolveEditScope(isUnique) : SafeZoneEditScope.InheritedReadOnly;
            bool editable = hasMap;
            string scopeTip = SafeZoneUiText.ScopeTip(scope);
            SafeZoneScopeControlState scopeState = SafeZoneRules.ResolveScopeControlState(hasMap, isUnique);
            string scopeLabel = SafeZoneRules.ScopeControlLabel(scopeState,
                T("Abysmal.Security.Zone.Manager.ScopeShared", "Shared"),
                T("Abysmal.Security.Zone.Manager.ScopeOverride", "Unique for this map"),
                T("Abysmal.Security.Zone.Manager.ScopeUnavailable", "No map"));
            string scopeControlTip;
            switch (scopeState)
            {
                case SafeZoneScopeControlState.Override:
                    scopeControlTip = T("Abysmal.Security.Zone.Manager.ScopeOverrideTip", "Unique for this map: this map uses its own safe-zone list and enabled default; edits stay isolated. Click to open the scope picker to link it back to the shared config or reset overrides.");
                    break;
                case SafeZoneScopeControlState.Inherits:
                    scopeControlTip = T("Abysmal.Security.Zone.Manager.ScopeSharedTip", "Shared (linked): this map uses the shared safe-zone list and enabled default; edits change the shared config for every linked map. Click to open the scope picker to unlink this map or reset overrides.");
                    break;
                default:
                    scopeControlTip = T("Abysmal.Security.Zone.Manager.SafeZoneScopeInherited", "No map selected: safe-zone edits are unavailable.");
                    break;
            }
            List<SafeZoneAssignmentService.SafeZoneCandidate> candidates = SafeZoneAssignmentService.SafeZoneCandidates(entries);
            bool canAdd = hasMap && entries.Count < SafeZoneRules.MaxZones && candidates.Count > 0;
            string addLabel = T("Abysmal.Security.Zone.Manager.SafeZoneAdd", "Add") + " (" + entries.Count + "/" + SafeZoneRules.MaxZones + ")";
            string addTip = map == null
                ? T("Abysmal.Security.Zone.Manager.NoMapTip", "No map is available.")
                : entries.Count >= SafeZoneRules.MaxZones
                    ? T("Abysmal.Security.Zone.Manager.SafeZoneMax", "Safe-zone list is full (5 zones).")
                    : candidates.Count == 0
                        ? T("Abysmal.Security.Zone.Manager.SafeZoneAllAdded", "Every zone from all maps is already in the safe-zone list.")
                        : T("Abysmal.Security.Zone.Manager.SafeZoneAddTip", "Add a safe zone from any map to the edited safe-zone list.") + "\n" + scopeTip;
            bool safeZonesEnabled = hasMap ? SafeZoneStore.CopyEffectiveMapEnabled(mapId) : SafeZoneStore.CopyDefaultEnabled();
            string onOffLabel = safeZonesEnabled
                ? T("Abysmal.Security.Zone.Manager.SafeZonesSwitchOn", "On")
                : T("Abysmal.Security.Zone.Manager.SafeZonesSwitchOff", "Off");
            SafeZoneEditScope enabledScope = SafeZoneRules.ResolveEnabledSwitchScope(isUnique);
            string switchMapLabel = SafeZoneUiText.MapLabel(map);
            string switchLabel = SafeZoneUi.Format1(T("Abysmal.Security.Zone.Manager.SafeZonesDefaultLabel", "Safe zones: {0}"), onOffLabel);
            string switchTip = enabledScope == SafeZoneEditScope.MapOverride
                ? SafeZoneUi.Format1(T("Abysmal.Security.Zone.Manager.SafeZonesSwitchTipMap", "Edits {0}'s per-map override enabled default. On: inheriting pawns on this map use safe zones. Off: they pause evaluations, triggers and restores without deleting zone lists. Explicit per-pawn overrides keep their value."), switchMapLabel)
                : SafeZoneUi.Format1(T("Abysmal.Security.Zone.Manager.SafeZonesSwitchTip", "Edits the global default enabled value shared by every inheriting map and pawn (current panel map: {0}). On: inheriting maps and pawns use safe zones. Off: they pause evaluations, triggers and restores without deleting zone lists. Explicit per-map and per-pawn overrides keep their value."), switchMapLabel);
            Rect header = new Rect(inner.x, inner.y, inner.width, SafeZoneHeaderHeight);
            string title = T("Abysmal.Security.Zone.Manager.SafeZonesTitle", "Safe zones");
            float addMax = Mathf.Max(0f, inner.width * SafeZoneAddMaxRatio);
            float addWidth = Mathf.Clamp(UiSpacing.FitLabelWidth(Text.CalcSize(addLabel).x, addMax), Mathf.Min(44f, addMax), 110f);
            float switchMax = Mathf.Max(0f, inner.width * SafeZoneSwitchMaxRatio);
            float switchWidth = Mathf.Clamp(UiSpacing.FitLabelWidth(Text.CalcSize(switchLabel).x, switchMax), Mathf.Min(64f, switchMax), 160f);
            float titlePreferred = SafeZoneUi.MeasureBoldWidth(title) + UiSpacing.EllipsisSlack + UiSpacing.EllipsisPadding;
            float scopePreferred = SafeZoneUi.MeasureRowWidth(scopeLabel) + UiSpacing.EllipsisSlack + UiSpacing.EllipsisPadding + UiSpacing.Pad * 2f;
            float available = inner.width - addWidth - switchWidth - UiSpacing.Pad * 3f;
            float titleWidth;
            if (available <= 0f) { titleWidth = 0f; }
            else if (titlePreferred + scopePreferred <= available) { titleWidth = titlePreferred; }
            else if (SafeZoneTitleMinWidth + scopePreferred <= available) { titleWidth = Mathf.Max(SafeZoneTitleMinWidth, available - scopePreferred); }
            else { titleWidth = Mathf.Clamp(available - scopePreferred, 0f, titlePreferred); }
            float gap = UiSpacing.Pad;
            float x = header.x;
            Rect titleRect = new Rect(x, header.y, Mathf.Clamp(titleWidth, 0f, Mathf.Max(0f, header.width)), header.height);
            x += titleRect.width + gap;
            float toggle = Mathf.Clamp(switchWidth, 0f, Mathf.Max(0f, header.xMax - x));
            Rect switchRect = new Rect(header.xMax - toggle, header.y, toggle, header.height);
            float add = Mathf.Clamp(addWidth, 0f, Mathf.Max(0f, switchRect.x - gap - x));
            Rect addRect = new Rect(switchRect.x - gap - add, header.y, add, header.height);
            Rect scopeRect = new Rect(x, header.y, Mathf.Max(0f, addRect.x - gap - x), header.height);
            SafeZoneUi.DrawBoldRowText(titleRect, title);
            TooltipHandler.TipRegion(titleRect, T("Abysmal.Security.Zone.Manager.SafeZonesTip", "Safe-zone list for the selected map (up to 5). Linked maps use the shared config: edits change the shared list and enabled default for every linked map. Unlink this map (unique) to isolate edits to this map. When the current zone becomes unsafe, undrafted free colonists move to the best safe zone. Ties favor more food, then more comfort, then this order."));
            if (scopeRect.width > 0f)
            {
                bool controlHovered = Mouse.IsOver(scopeRect) || scopeRect.Contains(Event.current.mousePosition);
                Widgets.DrawBoxSolid(scopeRect, UiColors.Card);
                UiBorder.Draw(scopeRect, UiBorderStyle.Standard, scopeState == SafeZoneScopeControlState.Override, controlHovered);
                SafeZoneUi.DrawRowText(UiInset.Horizontal(scopeRect, UiSpacing.Pad), scopeLabel);
                TooltipHandler.TipRegion(scopeRect, scopeControlTip);
                if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && scopeRect.Contains(Event.current.mousePosition))
                {
                    blockWindowDrag = true;
                    Event.current.Use();
                    ShowScopePicker();
                    return;
                }
            }
            if (SafeZoneUi.ButtonEllipsis(addRect, addLabel, canAdd, addTip)) { ShowSafeZoneCandidatePicker(entries, mapId); }
            if (SafeZoneUi.ButtonEllipsis(switchRect, switchLabel, true, switchTip, safeZonesEnabled ? UiColors.SelectionGreen : (Color?)null))
            {
                SaveSafeZoneEnabled(!safeZonesEnabled, entries, mapId);
            }
            safeZoneDrag.CancelIfReleased();
            float rowsTop = header.yMax + UiSpacing.Micro;
            bool bodyMode = UiDragGhost.DestinationBodyEnabled;
            int sourceIndex = editable && safeZoneDrag.IsAny ? safeZoneDrag.SourceIndex : -1;
            int gapIndex = UiDragGhost.GapIndex(safeZoneDrag, bodyMode);
            int visibleGapIndex = UiDragGap.VisibleGapIndex(gapIndex, sourceIndex);
            int visibleCount = UiDragGap.VisibleCount(entries.Count, gapIndex, sourceIndex);
            string dragLabel = sourceIndex >= 0 && sourceIndex < entries.Count ? SafeZoneUiText.SafeZoneLabelFor(entries[sourceIndex], map) : "";
            string dragTip = sourceIndex >= 0 && sourceIndex < entries.Count ? SafeZoneUiText.ManagerSafeZoneTooltip(entries[sourceIndex], map, editable) : "";
            int removeAt = -1;
            int slot = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                if (UiDragGap.Hidden(i, sourceIndex, gapIndex)) { continue; }
                int visibleIndex = UiDragGap.VisibleIndex(i, sourceIndex, gapIndex);
                if (gapIndex != UiDragGap.NoGap && visibleIndex == visibleGapIndex)
                {
                    UiDragGhost.DrawDestination(SafeZoneRowRect(inner, rowsTop, slot), UiDragAxis.Horizontal, true, true, null, dragLabel, dragTip);
                    slot++;
                }
                Rect row = SafeZoneRowRect(inner, rowsTop, slot);
                if (DrawSafeZoneRow(row, entries, i, map, editable)) { removeAt = i; break; }
                if (!bodyMode && safeZoneDrag.Active && safeZoneDrag.TargetIndex == i)
                {
                    UiDragGhost.DrawDestination(row, UiDragAxis.Horizontal, safeZoneDrag.TargetBefore, false);
                }
                slot++;
            }
            if (removeAt >= 0) { entries.RemoveAt(removeAt); SaveSafeZones(entries, mapId); return; }
            if (gapIndex != UiDragGap.NoGap && visibleGapIndex == visibleCount)
            {
                UiDragGhost.DrawDestination(SafeZoneRowRect(inner, rowsTop, slot), UiDragAxis.Horizontal, true, true, null, dragLabel, dragTip);
            }
            if (safeZoneDrag.IsAny && Event.current.type == EventType.MouseDrag)
            {
                Vector2 mouse = Event.current.mousePosition;
                if (safeZoneDrag.UpdateMoved(mouse, UiDragState.DragThreshold))
                {
                    float rowsBottom = rowsTop + entries.Count * (SafeZoneRowHeight + SafeZoneRowGap);
                    if (mouse.x < inner.x || mouse.x > inner.xMax || mouse.y < rowsTop || mouse.y > rowsBottom) { safeZoneDrag.ClearTarget(); }
                }
            }
            if (safeZoneDrag.IsAny && Event.current.type == EventType.MouseUp)
            {
                bool completed = safeZoneDrag.TryComplete(out UiDragResult result);
                if (completed && editable) { MoveSafeZoneEntryTo(entries, result.SourceIndex, result.TargetIndex, mapId); }
                safeZoneDrag.Cancel();
                Event.current.Use();
            }
            if (safeZoneDrag.Active && sourceIndex >= 0 && sourceIndex < entries.Count)
            {
                string label = SafeZoneUiText.SafeZoneLabelFor(entries[sourceIndex], map);
                string tooltip = SafeZoneUiText.ManagerSafeZoneTooltip(entries[sourceIndex], map, editable);
                UiDragGhost.DrawFloating(null, label, Event.current.mousePosition, new Vector2(0f, SafeZoneRowHeight), null, tooltip);
            }
        }

        private static Rect SafeZoneRowRect(Rect inner, float rowsTop, int index)
        {
            return new Rect(inner.x, rowsTop + index * (SafeZoneRowHeight + SafeZoneRowGap), inner.width, SafeZoneRowHeight);
        }

        private bool DrawSafeZoneRow(Rect row, List<string> entries, int index, Map? map, bool editable)
        {
            string name = entries[index];
            string label = SafeZoneUiText.SafeZoneLabelFor(name, map);
            Area? area = SafeZoneAssignmentService.ResolveSafeZoneArea(map, name);
            SafeZoneEntryState state = SafeZoneRules.ResolveEntryState(area != null, area != null ? area.TrueCount : 0);
            bool hovered = Mouse.IsOver(row) || row.Contains(Event.current.mousePosition);
            Widgets.DrawBoxSolid(row, UiColors.Card);
            if (hovered) { Widgets.DrawHighlight(row); }
            Color? borderState = state == SafeZoneEntryState.MissingZone ? UiColors.SafeZoneInvalid : (Color?)null;
            UiBorder.Draw(row, UiBorderStyle.Standard, false, hovered, borderState);
            SafeZoneUi.DrawRowText(new Rect(row.x + UiSpacing.RowPadding, row.y, Mathf.Max(0f, row.width - UiSpacing.RowPadding * 2f), row.height), label);
            TooltipHandler.TipRegion(row, SafeZoneUiText.ManagerSafeZoneTooltip(name, map, editable));
            if (row.Contains(Event.current.mousePosition)) { blockWindowDrag = true; }
            if (!editable) { return false; }
            if (Event.current.type == EventType.MouseDrag && safeZoneDrag.IsAny)
            {
                Vector2 mouse = Event.current.mousePosition;
                if (safeZoneDrag.UpdateMoved(mouse, UiDragState.DragThreshold) && Mouse.IsOver(row))
                {
                    safeZoneDrag.Hover(new UiDragTarget(index, name, UiDragGhost.IsBefore(row, UiDragAxis.Horizontal, mouse)), mouse);
                    Event.current.Use();
                }
                return false;
            }
            if (!safeZoneDrag.IsAny && Event.current.type == EventType.MouseDown && row.Contains(Event.current.mousePosition))
            {
                blockWindowDrag = true;
                if (Event.current.button == 1) { Event.current.Use(); return true; }
                if (Event.current.button == 0) { safeZoneDrag.Begin(index, name, Event.current.mousePosition); Event.current.Use(); }
            }
            return false;
        }

        private void ShowSafeZoneCandidatePicker(List<string> entries, int mapId)
        {
            if (mapId < 0) { return; }
            List<SafeZoneAssignmentService.SafeZoneCandidate> candidates = SafeZoneAssignmentService.SafeZoneCandidates(entries);
            if (candidates.Count == 0) { return; }
            Find.WindowStack.Add(new Dialog_SafeZoneCandidatePicker(candidates, delegate(SafeZoneAssignmentService.SafeZoneCandidate candidate)
            {
                string name = (candidate.Name ?? "").Trim();
                if (name.Length == 0 || SafeZoneRules.ContainsName(entries, name) || entries.Count >= SafeZoneRules.MaxZones) { return; }
                entries.Add(name);
                SaveSafeZones(entries, mapId);
            }));
        }

        private void ShowScopePicker()
        {
            Map? panelMap = selectedMap;
            int mapId = panelMap != null ? panelMap.uniqueID : SafeZoneRules.UnsetMapUniqueId;
            bool hasMap = panelMap != null;
            bool hasMapOverride = hasMap && SafeZoneStore.HasMapOverride(mapId);
            SafeZoneScopeControlState state = SafeZoneRules.ResolveScopeControlState(hasMap, hasMapOverride);
            bool canToggle = SafeZoneRules.CanToggleMapOverride(hasMap);
            bool hasMapOverrides = SafeZoneService.HasAnyMapOverrides();
            bool hasPawnOverrides = SafeZoneService.HasAnyPawnOverrides();
            bool hasPawnOverridesOnMap = hasMap && SafeZoneService.HasPawnOverridesOnMap(mapId);
            List<SafeZoneScopeMenuEntry> entries = SafeZoneRules.BuildScopeMenuEntries(state, canToggle, hasMapOverrides, hasPawnOverrides, hasPawnOverridesOnMap);
            Find.WindowStack.Add(new Dialog_SafeZoneScopePicker(entries, hasMap, delegate(SafeZoneScopeMenuEntryKind kind)
            {
                if (kind == SafeZoneScopeMenuEntryKind.ToggleOverride) { ToggleMapLink(mapId, hasMapOverride); return; }
                HandleScopeReset(kind, mapId);
            }));
        }

        private void ToggleMapLink(int mapId, bool isUnique)
        {
            if (!SafeZoneRules.CanToggleMapOverride(mapId >= 0)) { return; }
            if (isUnique) { SafeZoneStore.DisableMapOverride(mapId); }
            else { SafeZoneStore.EnableMapOverride(mapId); }
            RefreshSafeZonesAfterChange();
        }

        private void HandleScopeReset(SafeZoneScopeMenuEntryKind kind, int mapId)
        {
            int reset;
            switch (kind)
            {
                case SafeZoneScopeMenuEntryKind.ResetAllOverrides: reset = SafeZoneService.ResetAllOverrides(); break;
                case SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides: reset = SafeZoneService.ResetAllPawnOverrides(); break;
                case SafeZoneScopeMenuEntryKind.ResetAllMapOverrides: reset = SafeZoneService.ResetAllMapOverrides(); break;
                case SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap: reset = SafeZoneService.ResetAllPawnOverridesOnMap(mapId); break;
                default: return;
            }
            RefreshSafeZonesAfterChange();
            if (reset > 0)
            {
                ShowTransientWarning(SafeZoneUi.Format1(T("Abysmal.Security.Zone.Manager.SafeZonesResetDone", "Reset {0} safe-zone override(s) to the shared config."), reset));
            }
        }

        private void RefreshSafeZonesAfterChange()
        {
            safeZoneLoaded = false;
            safeZoneDrag.Cancel();
            SafeZoneTriggers.Notify(SafeZoneTrigger.Manual, selectedMap);
        }

        private void MoveSafeZoneEntryTo(List<string> entries, int source, int target, int mapId)
        {
            if (source < 0 || source >= entries.Count || target < 0 || target >= entries.Count || source == target) { return; }
            string moved = entries[source];
            entries.RemoveAt(source);
            entries.Insert(Mathf.Clamp(target, 0, entries.Count), moved);
            SaveSafeZones(entries, mapId);
        }

        private void SaveSafeZones(List<string> entries, int mapId)
        {
            safeZoneDrag.Cancel();
            if (mapId < 0) { return; }
            SafeZoneEditScope scope = SafeZoneStore.PrepareMapEdit(mapId);
            bool saved;
            if (scope == SafeZoneEditScope.MapOverride) { saved = SafeZoneStore.SaveMapOverride(mapId, entries, SafeZoneStore.CopyEffectiveMapEnabled(mapId)); }
            else if (scope == SafeZoneEditScope.GlobalDefault) { saved = SafeZoneStore.SaveNames(entries); }
            else { return; }
            if (saved)
            {
                safeZoneStoreVersion = SafeZoneStore.Version;
                safeZoneLoaded = false;
                SafeZoneTriggers.Notify(SafeZoneTrigger.Manual, selectedMap);
                return;
            }
            safeZoneLoaded = false;
            ShowTransientWarning(T("Abysmal.Security.Zone.Manager.SafeZoneSaveFailed", "Could not save the safe-zone list."));
        }

        private void SaveSafeZoneEnabled(bool enabled, List<string> entries, int mapId)
        {
            if (mapId < 0) { return; }
            SafeZoneEditScope switchScope = SafeZoneStore.PrepareMapEdit(mapId);
            bool saved;
            if (switchScope == SafeZoneEditScope.MapOverride) { saved = SafeZoneStore.SaveMapOverride(mapId, entries, enabled); }
            else if (switchScope == SafeZoneEditScope.GlobalDefault) { saved = SafeZoneStore.SaveDefaultEnabled(enabled); }
            else { return; }
            if (!saved) { return; }
            safeZoneStoreVersion = SafeZoneStore.Version;
            safeZoneLoaded = false;
            SafeZoneTriggers.Notify(SafeZoneTrigger.Manual, selectedMap);
        }

        private static void ShowTransientWarning(string message)
        {
            if (string.IsNullOrEmpty(message)) { return; }
            Messages.Message(message, MessageTypeDefOf.RejectInput, false);
        }

        private static string T(string key, string fallback) => AbysmalSecurityText.T(key, fallback);
    }

    /// <summary>Safe-zone UI text formatting: map/home labels, row labels and tooltips.</summary>
    internal static class SafeZoneUiText
    {
        internal static string MapLabel(Map? map) => map == null ? "\u2014" : map.ToString();

        internal static string HomeLabel(Map? map)
        {
            string label = map?.areaManager?.Home?.Label ?? "";
            return label.Length > 0 ? label : AbysmalSecurityText.T("Abysmal.Security.Zone.SafeZones.Home", "Home");
        }

        internal static string SafeZoneLabelFor(string name, Map? map)
        {
            if (SafeZoneRules.IsHomeKey(name)) { return HomeLabel(map); }
            Area? area = SafeZoneAssignmentService.ResolveSafeZoneArea(map, name);
            if (area != null)
            {
                string areaLabel = (area.Label ?? "").Trim();
                if (areaLabel.Length > 0) { return areaLabel; }
            }
            return (name ?? "").Trim();
        }

        internal static string ScopeTip(SafeZoneEditScope scope)
        {
            switch (scope)
            {
                case SafeZoneEditScope.MapOverride:
                    return AbysmalSecurityText.T("Abysmal.Security.Zone.Manager.SafeZoneScopeMapOverride", "Editing: this map's unique config (isolated to this map).");
                case SafeZoneEditScope.GlobalDefault:
                    return AbysmalSecurityText.T("Abysmal.Security.Zone.Manager.SafeZoneScopeGlobalDefault", "Editing: shared config (used by every linked map).");
                default:
                    return AbysmalSecurityText.T("Abysmal.Security.Zone.Manager.SafeZoneScopeInherited", "No map selected: safe-zone edits are unavailable.");
            }
        }

        internal static string ManagerSafeZoneTooltip(string name, Map? map, bool editable = true)
        {
            string label = SafeZoneLabelFor(name, map);
            Area? area = SafeZoneAssignmentService.ResolveSafeZoneArea(map, name);
            int cellCount = area != null ? area.TrueCount : 0;
            SafeZoneEntryState state = SafeZoneRules.ResolveEntryState(area != null, cellCount);
            string tooltip = label
                + "\n" + SafeZoneUi.Format1(AbysmalSecurityText.T("Abysmal.Security.Zone.Manager.SafeZoneNameLine", "Stored name: {0}"), name ?? "")
                + "\n" + SafeZoneStateTip(state, label, cellCount)
                + "\n" + AbysmalSecurityText.T("Abysmal.Security.Zone.Manager.SafeZoneStateTip", "Default = area exists on this map. Red = no area with this name exists on this map.")
                + "\n" + DragTipLine();
            tooltip += HomeTipLine(name);
            if (!editable) { tooltip += "\n" + ScopeTip(SafeZoneEditScope.InheritedReadOnly); }
            return tooltip;
        }

        private static string SafeZoneStateTip(SafeZoneEntryState state, string label, int cellCount)
        {
            switch (state)
            {
                case SafeZoneEntryState.MissingZone:
                    return SafeZoneUi.Format1(AbysmalSecurityText.T("Abysmal.Security.Zone.Manager.SafeZoneStateMissingZone", "Missing zone: no area named \"{0}\" exists on this map."), label);
                case SafeZoneEntryState.NoSpace:
                    return SafeZoneUi.Format1(AbysmalSecurityText.T("Abysmal.Security.Zone.Manager.SafeZoneStateNoSpace", "The area for \"{0}\" on this map has no cells (no space)."), label);
                default:
                    return SafeZoneUi.Format2(AbysmalSecurityText.T("Abysmal.Security.Zone.Manager.SafeZoneStateOk", "Area \"{0}\" exists on this map ({1} cell(s)); list entry OK."), label, cellCount);
            }
        }

        private static string DragTipLine() => AbysmalSecurityText.T("Abysmal.Security.Zone.SafeZones.DragTip", "Left-drag to reorder; right-click to remove.");

        private static string HomeTipLine(string? name)
        {
            return SafeZoneRules.IsHomeKey(name)
                ? "\n" + AbysmalSecurityText.T("Abysmal.Security.Zone.SafeZones.HomeTip", "Home is the map's home area; removing it leaves the list empty until you add another zone.")
                : "";
        }
    }
}
