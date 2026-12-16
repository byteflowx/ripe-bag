using System;
using System.Collections.Generic;
using App.Scripts.Core.Constants;
using App.Scripts.Domain.Items;
using App.Scripts.Domain.Onboarding;
using App.Scripts.Domain.Runs;
using App.Scripts.Engine.Localization;
using App.Scripts.UI.Constants;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Components.Game
{
    public sealed class TutorialGuide
    {
        private const int NO_STEP = -1;
        private const string SOLD_HINT = "sold";
        private const string FAIR_HINT = "fair";
        private const string SELL_HINT = "sell";
        private const string GOAL_HINT = "goal";
        private const string FULL_HINT = "full";
        private const float PADDING = 16f;
        private const float GOAL_PADDING = 40f;

        private static readonly string[] _basicHints = { FAIR_HINT, SELL_HINT, SOLD_HINT, GOAL_HINT };
        private static readonly GameActionKind[] _nothing = Array.Empty<GameActionKind>();
        private static readonly GameActionKind[] _buy = { GameActionKind.Buy };
        private static readonly GameActionKind[] _buyOrWait = { GameActionKind.Buy, GameActionKind.Wait };
        private static readonly GameActionKind[] _sell = { GameActionKind.Sell };

        private readonly IOnboardingService _onboarding;
        private readonly List<TipDefinition> _steps = new();
        private readonly List<TipDefinition> _hints = new();
        private int _step = NO_STEP;

        public TipDefinition Current { get; private set; }
        public bool ShowsSkip => _step != NO_STEP || (Current != null && Array.IndexOf(_basicHints, Current.Id) >= 0);

        public TutorialGuide(IOnboardingService onboarding, ILocalizationService localization, ItemCatalog catalog, HudView hud, DayStripView days, BagView bag, StallView stall, Func<Run> run)
        {
            _onboarding = onboarding;

            Func<string> Text(string key) => () => localization.GetString(key);

            _steps.Add(new TipDefinition(null, Text(LocalizationKeys.TUTORIAL_BUY_FIRST), null, null, () => stall.Root, _buy, false, PADDING));
            _steps.Add(new TipDefinition(null, Text(LocalizationKeys.TUTORIAL_BUY_SECOND), null, null, () => stall.Root, _buy, false, PADDING));
            _steps.Add(new TipDefinition(null, Text(LocalizationKeys.TUTORIAL_DAY_PASSES), IconClasses.SUN, null, () => bag.Root, _nothing, false, PADDING));
            _steps.Add(new TipDefinition(null, Text(LocalizationKeys.TUTORIAL_CHART), IconClasses.POINTER, null, () => run().Bag.Count > 0 ? bag.CardOf(run().Bag[0].Uid) : null, _nothing, false, PADDING));
            _steps.Add(new TipDefinition(null, Text(LocalizationKeys.TUTORIAL_WAIT), null, null, () => stall.Root, _buyOrWait, false, PADDING));

            _hints.Add(new TipDefinition(SOLD_HINT, Text(LocalizationKeys.HINT_SALE_TAKES_DAY), IconClasses.SUN, r => !r.IsOver && r.HasSold, () => days.Root, _nothing, false, PADDING));
            _hints.Add(new TipDefinition(FAIR_HINT, Text(LocalizationKeys.HINT_FAIR_DAY), null, r => !r.IsOver && r.IsFairToday && r.Bag.Count > 0, () => days.Root, _nothing, false, PADDING));
            _hints.Add(new TipDefinition(SELL_HINT, Text(LocalizationKeys.HINT_SELL_NOW), null, r => !r.IsOver && RipeItem(r) != null, () => RipeItem(run()) is BagItem item ? bag.CardOf(item.Uid) : null, _sell, true, PADDING));
            _hints.Add(new TipDefinition(GOAL_HINT, Text(LocalizationKeys.HINT_GOAL), null, r => !r.IsOver && r.HasSold && r.Day > r.FirstSaleDay + 1, () => hud.Goal, _nothing, false, GOAL_PADDING));
            _hints.Add(new TipDefinition(FULL_HINT, Text(LocalizationKeys.HINT_BAG_FULL), null, r => !r.IsOver && r.IsBagFull, () => bag.Root, _nothing, false, PADDING));

            foreach (ItemDefinition carrier in catalog.Items)
            {
                AgingAura aura = carrier.Aura;

                if (aura == null || _hints.Exists(hint => hint.Id == aura.Id))
                    continue;

                _hints.Add(new TipDefinition(aura.Id, () => aura.ShopHint.GetLocalizedString(), null, r => !r.IsOver && OfferWith(r, aura) != null, () => stall.CardOf(OfferWith(run(), aura)), _nothing, false, PADDING));
            }
        }

        public void Begin(bool teach)
        {
            _step = teach ? 0 : NO_STEP;

            if (teach)
                _onboarding.ForgetHints(_basicHints);
        }

        public void Refresh(Run run)
        {
            Current = null;

            if (run.IsOver)
                return;

            if (_step != NO_STEP)
            {
                Current = _steps[_step];
                return;
            }

            foreach (TipDefinition hint in _hints)
            {
                if (_onboarding.WasHintShown(hint.Id) || !hint.IsDue(run))
                    continue;

                Current = hint;
                return;
            }
        }

        public void Advance()
        {
            if (_step != NO_STEP)
                Forward();
            else if (Current != null)
                _onboarding.MarkHintShown(Current.Id);
        }

        public void OnMoved() => Forward();

        public void MarkShown(TipDefinition tip) => _onboarding.MarkHintShown(tip.Id);

        public void Skip()
        {
            _step = NO_STEP;
            _onboarding.CompleteTutorial();

            foreach (string hint in _basicHints)
                _onboarding.MarkHintShown(hint);
        }

        private void Forward()
        {
            if (_step == NO_STEP || ++_step < _steps.Count)
                return;

            _step = NO_STEP;
            _onboarding.CompleteTutorial();
        }

        private static BagItem RipeItem(Run run)
        {
            BagItem ripe = null;
            int best = 0;

            foreach (BagItem item in run.Bag)
            {
                ItemOutlook outlook = run.OutlookOf(item);

                if (!outlook.IsBestDayToSell || outlook.Price <= best)
                    continue;

                ripe = item;
                best = outlook.Price;
            }

            return ripe;
        }

        private static ItemDefinition OfferWith(Run run, AgingAura aura)
        {
            foreach (ItemDefinition offer in run.Offers)
            {
                if (offer.Aura == aura)
                    return offer;
            }

            return null;
        }
    }
}
