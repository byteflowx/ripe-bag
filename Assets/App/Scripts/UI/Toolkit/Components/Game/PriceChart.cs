using System.Collections.Generic;
using App.Scripts.Domain.Runs;
using App.Scripts.UI.Constants;
using UnityEngine;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Components.Game
{
    public static class PriceChart
    {
        private const string CHART_CLASS = "chart";
        private const string COLUMN_CLASS = "chart__column";
        private const string COLUMN_FAIR_CLASS = "chart__column--fair";
        private const string COLUMN_PAST_CLASS = "chart__column--past";
        private const string COLUMN_TODAY_CLASS = "chart__column--today";
        private const string BAR_CLASS = "chart__bar";
        private const string MARKER_CLASS = "chart__marker";
        private const string MARKER_ICON_CLASS = "chart__marker-icon";
        private const float MIN_SCALE = 0.4f;
        private const float MAX_SCALE = 1f;
        private const float MIN_BAR_PERCENT = 5f;
        private const float FULL_PERCENT = 100f;

        public static VisualElement Build(IReadOnlyList<PricePoint> history, IReadOnlyList<PricePoint> forecast, bool marksToday, int topValue, string className, List<VisualElement> markers)
        {
            List<PricePoint> points = new(history);
            points.AddRange(forecast);

            int highest = 1;

            foreach (PricePoint point in points)
                highest = Mathf.Max(highest, point.Value);

            float scale = Mathf.Clamp(Mathf.Sqrt(highest / (float)topValue), MIN_SCALE, MAX_SCALE);
            int end = points.Count;

            while (end > history.Count + 1 && points[end - 1].Value == 0 && points[end - 2].Value == 0)
                end--;

            VisualElement chart = GameElementFactory.Element(CHART_CLASS);
            chart.AddToClassList(className);

            for (int i = 0; i < end; i++)
            {
                bool isToday = marksToday && i == history.Count;
                VisualElement column = GameElementFactory.Element(COLUMN_CLASS);
                column.EnableInClassList(COLUMN_FAIR_CLASS, points[i].IsFairDay);
                column.EnableInClassList(COLUMN_PAST_CLASS, i < history.Count);
                column.EnableInClassList(COLUMN_TODAY_CLASS, isToday);

                VisualElement bar = GameElementFactory.Element(BAR_CLASS);
                int value = points[i].Value;
                bar.style.height = Length.Percent(value == 0 ? 0f : Mathf.Max(MIN_BAR_PERCENT, FULL_PERCENT * scale * value / highest));
                column.Add(bar);

                if (isToday)
                {
                    VisualElement marker = GameElementFactory.Element(MARKER_CLASS);
                    marker.Add(GameElementFactory.Icon(IconClasses.POINTER, MARKER_ICON_CLASS));
                    column.Add(marker);
                    markers.Add(marker);
                }

                chart.Add(column);
            }

            return chart;
        }
    }
}
