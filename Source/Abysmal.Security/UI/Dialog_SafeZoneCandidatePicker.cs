using System;
using System.Collections.Generic;
using System.Linq;
using Abysmal.Framework.UI.Layout;
using Abysmal.Security.Core;
using Abysmal.Security.Services;
using UnityEngine;
using Verse;

namespace Abysmal.Security.UI
{
    /// <summary>
    /// Safe-zone candidate picker: search field, arrow keys, Enter, hover/zebra rows,
    /// no initial selection, draggable and non-resizable, up to ten visible rows with
    /// scroll. Candidates are aggregated unique zone names across every map.
    /// </summary>
    internal sealed class Dialog_SafeZoneCandidatePicker : Window
    {
        private const float RowHeight = 44f;
        private const float RowGap = UiSpacing.Pad;
        private const int TooltipMapsPerRow = 3;
        private const float WindowMargin = 18f;

        private readonly List<SafeZoneAssignmentService.SafeZoneCandidate> candidates;
        private readonly Action<SafeZoneAssignmentService.SafeZoneCandidate> onPick;
        private readonly object scrollOwner = new object();
        private string search = "";
        private Vector2 scroll;
        private int selectedIndex = -1;
        private bool initialSizeComputed;
        private Vector2 computedInitialSize;

        public Dialog_SafeZoneCandidatePicker(
            List<SafeZoneAssignmentService.SafeZoneCandidate> candidates,
            Action<SafeZoneAssignmentService.SafeZoneCandidate> onPick)
        {
            this.candidates = candidates ?? new List<SafeZoneAssignmentService.SafeZoneCandidate>();
            this.onPick = onPick;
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
                    for (int i = 0; i < candidates.Count; i++)
                    {
                        SafeZoneAssignmentService.SafeZoneCandidate candidate = candidates[i];
                        if (candidate == null) { continue; }
                        maxLabel = Math.Max(maxLabel, SafeZoneUi.MeasureTextWidth(RowLabel(candidate)));
                        maxLabel = Math.Max(maxLabel, SafeZoneUi.MeasureTextWidth(RowDetail(candidate)));
                    }
                    float contentWidth = maxLabel + UiSpacing.EllipsisSlack + UiSpacing.EllipsisPadding + UiSpacing.Small * 4f;
                    float width = SafeZoneUi.ClampWindowWidth(contentWidth + SafeZoneUi.BodyPadding * 2f, 0f, Verse.UI.screenWidth, SafeZoneUi.ScreenMargin);
                    int visible = Math.Min(candidates.Count, UiSpacing.MaxVisibleRows);
                    float rowsHeight = visible <= 0 ? 30f : visible * RowHeight + (visible - 1) * RowGap;
                    float height = SafeZoneUi.HeaderHeight + SafeZoneUi.BodyPadding * 2f
                        + UiSpacing.ControlHeight + RowGap + rowsHeight + WindowMargin * 2f;
                    height = SafeZoneUi.ClampWindowHeight(height, 0f, Verse.UI.screenHeight, SafeZoneUi.ScreenMargin);
                    computedInitialSize = new Vector2(width, height);
                }
                return computedInitialSize;
            }
        }

        public override void DoWindowContents(Rect inRect)
        {
            Text.Font = GameFont.Small;
            SafeZoneUi.DrawFrame(inRect, Title(), null, out Rect content);
            UiRows rows = new UiRows(content, UiSpacing.ControlHeight, RowGap);
            Rect searchRow = rows.Next();
            string previousSearch = search;
            search = SafeZoneUi.SearchField(searchRow, search,
                T("Abysmal.Security.Zone.SafeZoneCandidateSearchTip", "Search safe zones by name or map."));
            if (!string.Equals(previousSearch, search, StringComparison.Ordinal))
            {
                selectedIndex = -1;
                scroll = Vector2.zero;
            }
            List<SafeZoneAssignmentService.SafeZoneCandidate> matches = FilteredCandidates();
            SafeZoneUi.HandleListKeys(matches.Count, ref selectedIndex);
            if (SafeZoneUi.TryConsumeConfirm())
            {
                PickSelected(matches);
                return;
            }
            Rect listRect = rows.Remaining;
            if (matches.Count == 0)
            {
                SafeZoneUi.DrawEmptyState(listRect, T("Abysmal.Security.Common.NoMatches", "No matches"));
                return;
            }
            float contentHeight = Mathf.Max(listRect.height, ListContentHeight(matches.Count));
            SafeZoneUi.ScrollPane(listRect, ref scroll, contentHeight, scrollOwner, delegate(Rect view)
            {
                for (int i = 0; i < matches.Count; i++)
                {
                    SafeZoneAssignmentService.SafeZoneCandidate candidate = matches[i];
                    Rect row = new Rect(0f, i * (RowHeight + RowGap), view.width, RowHeight);
                    bool clicked = SafeZoneUi.DrawPickerRowTwoLine(row, i,
                        RowLabel(candidate), RowDetail(candidate), i == selectedIndex, RowTooltip(candidate));
                    if (clicked)
                    {
                        selectedIndex = i;
                        Pick(candidate);
                        return;
                    }
                }
            });
        }

        private static float ListContentHeight(int rowCount)
        {
            return rowCount <= 0 ? 0f : rowCount * RowHeight + (rowCount - 1) * RowGap;
        }

        private List<SafeZoneAssignmentService.SafeZoneCandidate> FilteredCandidates()
        {
            string term = (search ?? "").Trim();
            return candidates.Where(candidate => candidate != null)
                .Where(candidate => SafeZoneRules.CandidateMatchesSearch(term, candidate.Label, candidate.Name, candidate.MapLabels))
                .ToList();
        }

        private void PickSelected(List<SafeZoneAssignmentService.SafeZoneCandidate> matches)
        {
            if (selectedIndex < 0 || selectedIndex >= matches.Count) { return; }
            Pick(matches[selectedIndex]);
        }

        private void Pick(SafeZoneAssignmentService.SafeZoneCandidate candidate)
        {
            onPick?.Invoke(candidate);
            Close();
        }

        private static string Title() => T("Abysmal.Security.Zone.SafeZoneCandidatePickerTitle", "Add safe zone");
        private static string RowLabel(SafeZoneAssignmentService.SafeZoneCandidate candidate) => SafeZoneRules.CandidateRowLabel(candidate.Label, candidate.Name);
        private static string RowDetail(SafeZoneAssignmentService.SafeZoneCandidate candidate) => SafeZoneRules.CandidateMapsDetail(candidate.MapLabels);

        private static string RowTooltip(SafeZoneAssignmentService.SafeZoneCandidate candidate)
        {
            return SafeZoneRules.CandidateTooltip(candidate.Label, candidate.Name,
                T("Abysmal.Security.Zone.SafeZoneCandidateMapsTip", "Maps with this zone:"),
                candidate.MapLabels, TooltipMapsPerRow);
        }

        private static string T(string key, string fallback)
        {
            return AbysmalSecurityText.T(key, fallback);
        }
    }
}
