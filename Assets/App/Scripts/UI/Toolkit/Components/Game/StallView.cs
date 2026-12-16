using System;
using System.Collections.Generic;
using App.Scripts.Domain.Items;
using App.Scripts.Domain.Runs;
using App.Scripts.UI.Constants;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Components.Game
{
    public sealed class StallView
    {
        private const int AWNING_STRIPES = 18;
        private const string STRIPE_CLASS = "stall__stripe";
        private const string STRIPE_LIGHT_CLASS = "stall__stripe--light";
        private const string OFFERS_CLASS = "offers";
        private const string OFFER_CLASS = "offer";
        private const string OFFER_DISABLED_CLASS = "offer--disabled";
        private const string NAME_CLASS = "offer__name";
        private const string MIDDLE_CLASS = "offer__middle";
        private const string PICTURE_CLASS = "offer__picture";
        private const string CHART_CLASS = "offer__chart";
        private const string AURA_CLASS = "offer__aura";
        private const string AURA_ICON_CLASS = "offer__aura-icon";
        private const string BUTTON_CLASS = "offer__button";
        private const string BUTTON_DISABLED_CLASS = "btn--disabled";

        private readonly VisualElement _shop;
        private readonly string _skipDayTitle;
        private readonly Dictionary<ItemDefinition, VisualElement> _cards = new();
        private readonly Dictionary<ItemDefinition, VisualElement> _pictures = new();

        public VisualElement Root { get; }

        public StallView(VisualElement root, VisualElement awning, VisualElement shop, string skipDayTitle)
        {
            Root = root;
            _shop = shop;
            _skipDayTitle = skipDayTitle;

            for (int i = 0; i < AWNING_STRIPES; i++)
            {
                VisualElement stripe = GameElementFactory.Element(STRIPE_CLASS);
                stripe.EnableInClassList(STRIPE_LIGHT_CLASS, i % 2 == 1);
                awning.Add(stripe);
            }
        }

        public VisualElement CardOf(ItemDefinition item) => item == null ? null : _cards.GetValueOrDefault(item);

        public VisualElement PictureOf(ItemDefinition item) => _pictures.GetValueOrDefault(item);

        public void Render(Run run, int chartTop, Action<GameAction, VisualElement> dispatch)
        {
            _shop.Clear();
            _cards.Clear();
            _pictures.Clear();

            VisualElement offers = GameElementFactory.Element(OFFERS_CLASS);

            foreach (ItemDefinition item in run.Offers)
            {
                OfferOutlook outlook = run.OutlookOf(item);
                VisualElement picture = GameElementFactory.Picture(item.Stages[0].Icon, PICTURE_CLASS);
                VisualElement details = item.Aura != null
                    ? CreateAura(item.Aura)
                    : PriceChart.Build(Array.Empty<PricePoint>(), outlook.Forecast, false, chartTop, CHART_CLASS, null);
                GameAction buy = new(GameActionKind.Buy, item, 0, outlook.CanBuy);

                _cards[item] = CreateCard(item.Title.GetLocalizedString(), picture, details, buy, item.Price.ToString(), dispatch);
                _pictures[item] = picture;
                offers.Add(_cards[item]);
            }

            GameAction skip = new(GameActionKind.Wait, null, 0, run.CanWait);
            offers.Add(CreateCard(_skipDayTitle, GameElementFactory.Icon(IconClasses.MOON, PICTURE_CLASS), null, skip, run.Rules.WaitPrice.ToString(), dispatch));

            _shop.Add(offers);
        }

        private static VisualElement CreateCard(string title, VisualElement picture, VisualElement details, GameAction action, string price, Action<GameAction, VisualElement> dispatch)
        {
            VisualElement card = GameElementFactory.Element(OFFER_CLASS);
            VisualElement middle = GameElementFactory.Element(MIDDLE_CLASS);
            VisualElement button = GameElementFactory.Button(BUTTON_CLASS, action, dispatch, IconClasses.COIN, price);

            middle.Add(picture);

            if (details != null)
                middle.Add(details);

            button.EnableInClassList(BUTTON_DISABLED_CLASS, !action.IsEnabled);
            card.EnableInClassList(OFFER_DISABLED_CLASS, !action.IsEnabled);
            card.Add(GameElementFactory.Text(title, NAME_CLASS));
            card.Add(middle);
            card.Add(button);

            return card;
        }

        private static VisualElement CreateAura(AgingAura aura)
        {
            VisualElement effect = GameElementFactory.Element(AURA_CLASS);

            if (aura.AffectedTag != null)
                effect.Add(GameElementFactory.Picture(aura.AffectedTag.Icon, AURA_ICON_CLASS));

            effect.Add(GameElementFactory.Icon(aura.AgeRate < 1 ? IconClasses.PAUSE : IconClasses.FAST, AURA_ICON_CLASS));

            return effect;
        }
    }
}
