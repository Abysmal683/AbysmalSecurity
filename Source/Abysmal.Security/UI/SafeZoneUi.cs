using System;
using System.Collections.Generic;
using System.Globalization;
using Abysmal.Framework.UI.Layout;
using Abysmal.Security.Core;
using RimWorld;
using UnityEngine;
using Verse;

namespace Abysmal.Security.UI
{
    /// <summary>Vertical row cursor with a consistent gap.</summary>
    internal sealed class UiRows
    {
        private readonly float rowHeight;
        private readonly float gap;
        private Rect remaining;

        public UiRows(Rect rect, float rowHeight, float gap = UiSpacing.RowGap)
        {
            this.rowHeight = rowHeight;
            this.gap = gap;
            remaining = rect;
        }

        public Rect Next(float height = -1f)
        {
            float actualHeight = height > 0f ? height : rowHeight;
            Rect row = new Rect(remaining.x, remaining.y, remaining.width, actualHeight);
            remaining.y += actualHeight + gap;
            remaining.height = Mathf.Max(0f, remaining.height - actualHeight - gap);
            return row;
        }

        public Rect Remaining => remaining;
    }

    /// <summary>Compact IMGUI helpers shared by the Security safe-zone dialogs.</summary>
    internal static class SafeZoneUi
    {
        public const float HeaderHeight = UiSpacing.RowHeight;
        public const float BodyPadding = UiSpacing.Medium;
        public const float ScreenMargin = 16f;
        public const float MinWindowWidth = 360f;
        public const float MaxWindowWidth = 720f;
        public const float MinWindowHeight = 150f;
        private const string ExpandGlyph = "+";
        private const string CollapseGlyph = "\u2212";

        public static bool ButtonEllipsis(Rect rect, string label, bool enabled = true,
            string? tooltip = null, Color? tint = null)
        {
            string shown = Ellipsize(label, Mathf.Max(0f, rect.width - UiSpacing.Medium));
            string? fullTooltip = string.Equals(shown, label, StringComparison.Ordinal)
                ? tooltip : string.IsNullOrEmpty(tooltip) ? label : tooltip + "\n" + label;
            return Button(rect, shown, enabled, fullTooltip, tint);
        }

        private static string Ellipsize(string label, float width)
        {
            if (string.IsNullOrEmpty(label) || width <= 0f) { return ""; }
            if (Text.CalcSize(label).x <= width) { return label; }
            const string suffix = "...";
            if (Text.CalcSize(suffix).x > width) { return ""; }
            for (int length = label.Length - 1; length > 0; length--)
            {
                string candidate = string.Concat(label.AsSpan(0, length), suffix);
                if (Text.CalcSize(candidate).x <= width) { return candidate; }
            }
            return suffix;
        }

        public static string Format1(string format, object? arg0)
        {
            return (format ?? "").Replace("{0}", Stringify(arg0));
        }

        public static string Format2(string format, object? arg0, object? arg1)
        {
            return (format ?? "").Replace("{0}", Stringify(arg0)).Replace("{1}", Stringify(arg1));
        }

        private static string Stringify(object? value)
        {
            if (value == null) { return ""; }
            return value is IFormattable formattable
                ? formattable.ToString(null, CultureInfo.InvariantCulture)
                : value.ToString() ?? "";
        }

        public static bool Button(Rect rect, string label, bool enabled = true,
            string? tooltip = null, Color? tint = null)
        {
            if (!string.IsNullOrEmpty(tooltip)) { TooltipHandler.TipRegion(rect, tooltip); }
            if (enabled)
            {
                if (!tint.HasValue) { return Widgets.ButtonText(rect, label, true, true, true); }
                Color previous = GUI.color;
                GUI.color = tint.Value;
                bool clicked = Widgets.ButtonText(rect, label, true, true, true);
                GUI.color = previous;
                return clicked;
            }
            Color previousColor = GUI.color;
            GUI.color = new Color(0.55f, 0.55f, 0.55f, 0.70f);
            Widgets.ButtonText(rect, label, true, true, true);
            GUI.color = previousColor;
            return false;
        }

        public static void DrawRowText(Rect row, string? text)
        {
            UiText.DrawRowText(row, text ?? "");
        }

        public static void DrawBoldRowText(Rect row, string? text)
        {
            TextAnchor previousAnchor = Text.Anchor;
            bool previousWrap = Text.WordWrap;
            GUIStyle style = Text.CurFontStyle;
            FontStyle previousStyle = style.fontStyle;
            try
            {
                style.fontStyle = FontStyle.Bold;
                Text.Anchor = TextAnchor.MiddleLeft;
                Text.WordWrap = false;
                Widgets.LabelEllipses(row, text ?? "");
            }
            finally
            {
                style.fontStyle = previousStyle;
                Text.WordWrap = previousWrap;
                Text.Anchor = previousAnchor;
            }
        }

        public static float MeasureTextWidth(string? text, FontStyle style = FontStyle.Normal)
        {
            if (string.IsNullOrEmpty(text)) { return 0f; }
            GUIStyle guiStyle = Text.CurFontStyle;
            FontStyle previousStyle = guiStyle.fontStyle;
            bool previousWrap = Text.WordWrap;
            try
            {
                guiStyle.fontStyle = style;
                Text.WordWrap = false;
                return Text.CalcSize(text).x;
            }
            finally
            {
                guiStyle.fontStyle = previousStyle;
                Text.WordWrap = previousWrap;
            }
        }

        public static float MeasureBoldWidth(string? text) => MeasureTextWidth(text, FontStyle.Bold);
        public static float MeasureRowWidth(string? text) => MeasureTextWidth(text, FontStyle.Normal);

        public static void DrawFrame(Rect inRect, string title, string? tooltip, out Rect content)
        {
            Rect header = new Rect(inRect.x, inRect.y, inRect.width, HeaderHeight);
            Rect body = new Rect(inRect.x, header.yMax, inRect.width, Mathf.Max(0f, inRect.height - HeaderHeight));
            Color previousColor = GUI.color;
            GUI.color = Color.white;
            Widgets.DrawBoxSolid(body, UiColors.PanelBody);
            GUI.color = previousColor;
            content = UiInset.All(body, BodyPadding);
            Rect titleRect = new Rect(header.x, header.y,
                Mathf.Max(0f, header.width - UiSpacing.CloseButtonSize - UiSpacing.Small), header.height);
            GameFont previousFont = Text.Font;
            try
            {
                Text.Font = GameFont.Medium;
                DrawRowText(titleRect, title);
                if (!string.IsNullOrEmpty(tooltip) && Mouse.IsOver(titleRect))
                {
                    TooltipHandler.TipRegion(titleRect, tooltip);
                }
            }
            finally
            {
                Text.Font = previousFont;
            }
        }

        public static void DrawEmptyState(Rect listRect, string message)
        {
            Rect row = new Rect(listRect.x, listRect.y, listRect.width, 30f);
            Color previous = GUI.color;
            GUI.color = UiColors.DisabledText;
            DrawRowText(row, message);
            GUI.color = previous;
            if (!string.IsNullOrEmpty(message)) { TooltipHandler.TipRegion(row, message); }
        }

        public static string SearchField(Rect rect, string value, string? tooltip)
        {
            if (!string.IsNullOrEmpty(tooltip)) { TooltipHandler.TipRegion(rect, tooltip); }
            Event? current = Event.current;
            if (current != null && current.type == EventType.MouseDown && !rect.Contains(current.mousePosition))
            {
                GUI.FocusControl(null);
            }
            if (current != null && current.type == EventType.KeyDown
                && UiKeyBindings.IsEvent(current, KeyBindingDefOf.Cancel)
                && string.IsNullOrEmpty(GUI.GetNameOfFocusedControl()))
            {
                GUI.FocusControl(null);
                current.Use();
            }
            return Widgets.TextField(rect, value ?? "");
        }

        public static int MoveSelection(int current, int count, int delta)
        {
            if (count <= 0) { return -1; }
            int next = current < 0 ? (delta >= 0 ? 0 : count - 1) : current + delta;
            if (next < 0) { return 0; }
            return next >= count ? count - 1 : next;
        }

        public static bool HandleListKeys(int count, ref int selected)
        {
            Event? current = Event.current;
            if (current == null || current.type != EventType.KeyDown || count <= 0) { return false; }
            int delta;
            if (current.keyCode == KeyCode.DownArrow) { delta = 1; }
            else if (current.keyCode == KeyCode.UpArrow) { delta = -1; }
            else { return false; }
            selected = MoveSelection(selected, count, delta);
            current.Use();
            return true;
        }

        public static bool TryConsumeConfirm()
        {
            Event? current = Event.current;
            if (current == null || current.type != EventType.KeyDown) { return false; }
            if (current.keyCode != KeyCode.Return && current.keyCode != KeyCode.KeypadEnter) { return false; }
            current.Use();
            return true;
        }

        public static bool DrawPickerRowTwoLine(Rect row, int rowIndex, string label,
            string? detail, bool selected, string? tooltip)
        {
            if ((rowIndex & 1) == 1) { Widgets.DrawBoxSolid(row, UiColors.RowZebra); }
            bool hovered = Mouse.IsOver(row) || row.Contains(Event.current.mousePosition);
            if (selected || hovered) { UiBorder.Draw(row, UiBorderStyle.Standard, selected, hovered); }
            const float inset = 6f;
            float textX = row.x + inset;
            float textWidth = Mathf.Max(0f, row.width - inset * 2f);
            const float lineHeight = UiSpacing.XLarge;
            float firstY = row.y + Mathf.Max(0f, (row.height - lineHeight * 2f) * 0.5f);
            DrawRowText(new Rect(textX, firstY, textWidth, lineHeight), label ?? "");
            if (!string.IsNullOrEmpty(detail))
            {
                DrawRowText(new Rect(textX, firstY + lineHeight, textWidth, lineHeight), detail ?? "");
            }
            if (!string.IsNullOrEmpty(tooltip)) { TooltipHandler.TipRegion(row, tooltip); }
            Event? current = Event.current;
            if (current != null && current.type == EventType.MouseDown && current.button == 0
                && row.Contains(current.mousePosition))
            {
                current.Use();
                return true;
            }
            return false;
        }

        public static void ScrollPane(Rect outer, ref Vector2 scroll, float contentHeight,
            object owner, Action<Rect> draw)
        {
            UiScrollPane.Draw(outer, ref scroll, contentHeight, owner, draw, true, 0f, false);
        }

        public static bool SectionHeader(Listing_Standard list, string title, bool expanded)
        {
            Rect row = list.GetRect(UiSpacing.ControlHeight);
            if (Widgets.ButtonInvisible(row)) { expanded = !expanded; }
            TextAnchor previousAnchor = Text.Anchor;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(new Rect(row.x, row.y, 22f, row.height), expanded ? CollapseGlyph : ExpandGlyph);
            Widgets.Label(new Rect(row.x + 24f, row.y, Mathf.Max(0f, row.width - 24f), row.height), title ?? "");
            Widgets.DrawBoxSolid(new Rect(row.x, row.yMax - 1f, row.width, 1f),
                new Color(0.35f, 0.42f, 0.50f, 0.75f));
            Text.Anchor = previousAnchor;
            list.Gap(UiSpacing.RowGap);
            return expanded;
        }

        public static bool CheckboxRow(Listing_Standard list, string label, ref bool value, string? tooltip = null)
        {
            return CheckboxRow(list.GetRect(UiSpacing.ControlHeight), label, ref value, tooltip);
        }

        public static bool CheckboxRow(Rect row, string label, ref bool value, string? tooltip = null)
        {
            bool before = value;
            if (Mouse.IsOver(row)) { Widgets.DrawHighlight(row); }
            bool displayed = value;
            float iconSize = UiSpacing.IconMedium;
            Widgets.Checkbox(new Vector2(row.x + UiSpacing.Pad,
                row.y + Mathf.Max(0f, (row.height - iconSize) * 0.5f)), ref displayed, iconSize, false);
            if (displayed != value) { value = displayed; }
            TextAnchor previousAnchor = Text.Anchor;
            Text.Anchor = TextAnchor.MiddleLeft;
            float labelX = row.x + UiSpacing.Pad + iconSize + UiSpacing.Pad;
            Widgets.LabelEllipses(new Rect(labelX, row.y,
                Mathf.Max(0f, row.width - (labelX - row.x) - UiSpacing.Pad), row.height), label ?? "");
            Text.Anchor = previousAnchor;
            if (!string.IsNullOrEmpty(tooltip)) { TooltipHandler.TipRegion(row, tooltip); }
            if (displayed == before && Event.current != null
                && Event.current.type != EventType.Used && Widgets.ButtonInvisible(row))
            {
                value = !value;
            }
            return value != before;
        }

        public static void WeightSlider(Listing_Standard list, ref int value, string label, string tooltip)
        {
            value = SafeZoneWeights.Clamp(value);
            Rect row = list.GetRect(UiSpacing.ControlHeight);
            TooltipHandler.TipRegion(row, tooltip);
            value = Mathf.RoundToInt(Widgets.HorizontalSlider(row, value,
                SafeZoneWeights.MinWeight, SafeZoneWeights.MaxWeight, true, label));
            value = SafeZoneWeights.Clamp(value);
        }

        public static float ClampWindowWidth(float width, float minWidth, float screenWidth, float margin)
        {
            float usable = Mathf.Max(0f, screenWidth - margin * 2f);
            float cap = Mathf.Min(usable, MaxWindowWidth);
            float floor = Mathf.Min(Mathf.Max(minWidth, MinWindowWidth), cap);
            return Mathf.Clamp(width, floor, cap);
        }

        public static float ClampWindowHeight(float height, float minHeight, float screenHeight, float margin)
        {
            float usable = Mathf.Max(0f, screenHeight - margin * 2f);
            float floor = Mathf.Min(Mathf.Max(minHeight, MinWindowHeight), usable);
            return Mathf.Clamp(height, floor, usable);
        }
    }
}
