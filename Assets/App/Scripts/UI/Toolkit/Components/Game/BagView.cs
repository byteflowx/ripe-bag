using System;
using System.Collections.Generic;
using App.Scripts.Domain.Runs;
using App.Scripts.UI.Constants;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Components.Game
{
    public sealed class BagView
    {
        private const string SLOT_CLASS = "slot";
        private const string EMPTY_CLASS = "slot--empty";
        private const string MIDDLE_CLASS = "slot__middle";
        private const string PICTURE_CLASS = "slot__picture";
        private const string CHART_CLASS = "slot__chart";
        private const string SPEED_CLASS = "slot__speed";
        private const string BUTTON_CLASS = "slot__button";
        private const string MUTED_CLASS = "btn--muted";
        private const string AWAY_CLASS = "slot__away";
        private const string PIPS_CLASS = "slot__pips";
        private const string PIP_CLASS = "slot__pip";

        private readonly VisualElement _slots;
        private readonly Dictionary<int, VisualElement> _cards = new();
        private readonly Dictionary<int, VisualElement> _pictures = new();
        private readonly List<VisualElement> _markers = new();
        private readonly List<VisualElement> _departures = new();

        public VisualElement Root { get; }
        public IReadOnlyList<VisualElement> TodayMarkers => _markers;
        public IReadOnlyList<VisualElement> Departures => _departures;

        public BagView(VisualElement root, VisualElement slots)
        {
            Root = root;
            _slots = slots;
        }

        public VisualElement CardOf(int uid) => _cards.GetValueOrDefault(uid);

        public VisualElement PictureOf(int uid) => _pictures.GetValueOrDefault(uid);

        public void Render(Run run, int chartTop, IReadOnlyList<VectorImage> departed, Action<GameAction, VisualElement> dispatch)
        {
            _slots.Clear();
            _cards.Clear();
            _pictures.Clear();
            _markers.Clear();
            _departures.Clear();

            foreach (BagItem item in run.Bag)
                _slots.Add(CreateCard(run, item, chartTop, dispatch));

            for (int i = run.Bag.Count; i < run.Rules.BagSlots; i++)
            {
                VisualElement empty = GameElementFactory.Element(SLOT_CLASS);
                empty.AddToClassList(EMPTY_CLASS);

                if (_departures.Count < departed.Count)
                {
                    VisualElement away = GameElementFactory.Picture(departed[_departures.Count], AWAY_CLASS);
                    empty.Add(away);
                    _departures.Add(away);
                }

                _slots.Add(empty);
            }
        }

        private VisualElement CreateCard(Run run, BagItem item, int chartTop, Action<GameAction, VisualElement> dispatch)
        {
            ItemOutlook outlook = run.OutlookOf(item);
            VisualElement card = GameElementFactory.Element(SLOT_CLASS);
            VisualElement middle = GameElementFactory.Element(MIDDLE_CLASS);
            VisualElement picture = GameElementFactory.Picture(item.Stage.Icon, PICTURE_CLASS);

            middle.Add(picture);
            middle.Add(outlook.CastsAura ? CreatePips(outlook.AuraDaysLeft) : PriceChart.Build(item.History, outlook.Forecast, true, chartTop, CHART_CLASS, _markers));
            card.Add(middle);

            if (outlook.AgeRate != 1 && !outlook.IsWorthless)
                card.Add(GameElementFactory.Icon(outlook.AgeRate == 0 ? IconClasses.PAUSE : IconClasses.FAST, SPEED_CLASS));

            GameAction sell = new(GameActionKind.Sell, item.Definition, item.Uid);
            VisualElement button = outlook.IsWorthless
                ? GameElementFactory.Button(BUTTON_CLASS, sell, dispatch, IconClasses.TRASH, null)
                : GameElementFactory.Button(BUTTON_CLASS, sell, dispatch, IconClasses.COIN, outlook.Price.ToString());
            button.EnableInClassList(MUTED_CLASS, !outlook.IsBestDayToSell);
            card.Add(button);

            _cards[item.Uid] = card;
            _pictures[item.Uid] = picture;

            return card;
        }

        private static VisualElement CreatePips(int count)
        {
            VisualElement pips = GameElementFactory.Element(PIPS_CLASS);

            for (int i = 0; i < count; i++)
                pips.Add(GameElementFactory.Element(PIP_CLASS));

            return pips;
        }
    }
}
