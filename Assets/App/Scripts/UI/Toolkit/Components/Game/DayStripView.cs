using System.Collections.Generic;
using App.Scripts.Domain.Runs;
using App.Scripts.UI.Constants;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Components.Game
{
    public sealed class DayStripView
    {
        private const string CELL_CLASS = "days__cell";
        private const string SPACED_CLASS = "days__cell--spaced";
        private const string FAIR_CLASS = "days__cell--fair";
        private const string PAST_CLASS = "days__cell--past";
        private const string TODAY_CLASS = "days__cell--today";
        private const string MARKER_CLASS = "days__marker";
        private const string MARKER_ICON_CLASS = "days__marker-icon";

        private readonly List<Label> _cells = new();

        public VisualElement Root { get; }
        public VisualElement Marker { get; }
        public VisualElement Today => Marker.parent;

        public DayStripView(VisualElement root)
        {
            Root = root;
            Marker = GameElementFactory.Element(MARKER_CLASS);
            Marker.Add(GameElementFactory.Icon(IconClasses.POINTER, MARKER_ICON_CLASS));
        }

        public void Build(RunRules rules, string fairLabel)
        {
            for (int day = 1; day <= rules.Days; day++)
            {
                bool fair = rules.IsFairDay(day);
                Label cell = GameElementFactory.Text(fair ? fairLabel : string.Empty, CELL_CLASS);
                cell.EnableInClassList(FAIR_CLASS, fair);
                cell.EnableInClassList(SPACED_CLASS, day > 1);
                Root.Add(cell);
                _cells.Add(cell);
            }
        }

        public void Render(Run run)
        {
            for (int i = 0; i < _cells.Count; i++)
            {
                int day = i + 1;
                Label cell = _cells[i];
                cell.EnableInClassList(PAST_CLASS, day < run.Day);
                cell.EnableInClassList(TODAY_CLASS, day == run.Day);

                if (!run.Rules.IsFairDay(day))
                    cell.text = day == run.Day ? day.ToString() : string.Empty;
            }

            _cells[run.Day - 1].Add(Marker);
        }
    }
}
