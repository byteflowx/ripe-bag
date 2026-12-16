using System.Collections.Generic;
using App.Scripts.Domain.Items;

namespace App.Scripts.Domain.Runs
{
    public sealed class Run
    {
        private const int NO_ITEM = 0;
        private const int FORECAST_UID = -1;

        private readonly RunRules _rules;
        private readonly IReadOnlyList<ItemDefinition> _shopPool;
        private readonly IReadOnlyList<ScriptedOffers> _scriptedOffers;
        private readonly SeededRandom _random;
        private readonly List<BagItem> _bag = new();
        private readonly List<ItemDefinition> _offers = new();

        private int _nextUid = 1;

        public RunRules Rules => _rules;
        public int Day { get; private set; } = 1;
        public int Coins { get; private set; }
        public bool IsOver { get; private set; }
        public int FirstSaleDay { get; private set; }
        public int ClosingGain { get; private set; }
        public IReadOnlyList<BagItem> Bag => _bag;
        public IReadOnlyList<ItemDefinition> Offers => _offers;

        public bool IsTutorial => _scriptedOffers.Count > 0;
        public bool IsBagFull => _bag.Count >= _rules.BagSlots;
        public bool CanWait => !IsOver && Coins >= _rules.WaitPrice;
        public bool IsFairToday => _rules.IsFairDay(Day);
        public bool HasSold => FirstSaleDay > 0;

        private bool IsStuck => _bag.Count == 0 && !CanWait && !_offers.Exists(offer => offer.Price <= Coins);

        internal Run(RunRules rules, IReadOnlyList<ItemDefinition> shopPool, IReadOnlyList<ScriptedOffers> scriptedOffers, int seed)
        {
            _rules = rules;
            _shopPool = shopPool;
            _scriptedOffers = scriptedOffers;
            _random = new SeededRandom(seed);

            Coins = rules.StartCoins;
            RollOffers();
        }

        public PurchaseBlock CanBuy(ItemDefinition item)
        {
            if (IsOver)
                return PurchaseBlock.RunOver;

            if (IsBagFull)
                return PurchaseBlock.BagFull;

            return Coins < item.Price ? PurchaseBlock.NotEnoughCoins : PurchaseBlock.None;
        }

        public int PriceOf(BagItem item) => PriceOn(item, Day);

        public ItemOutlook OutlookOf(BagItem item)
        {
            List<PricePoint> forecast = ForecastOwned(item);
            PeakOf(forecast, 0, out int peakValue, out int peakDaysAhead);

            return new ItemOutlook(item, PriceOf(item), forecast, peakValue, peakDaysAhead, AgeRate(item, _bag), AuraDaysLeft(item));
        }

        public OfferOutlook OutlookOf(ItemDefinition offer)
        {
            List<PricePoint> forecast = ForecastPurchase(offer);
            PeakOf(forecast, 1, out int peakValue, out int _);

            return new OfferOutlook(offer, forecast, peakValue, CanBuy(offer));
        }

        internal bool TryBuy(ItemDefinition item, out DayReport report)
        {
            report = null;

            if (CanBuy(item) != PurchaseBlock.None)
                return false;

            Coins -= item.Price;

            BagItem bought = new(_nextUid++, item);
            _bag.Add(bought);
            report = EndDay(bought);

            return true;
        }

        internal bool TryWait(out DayReport report)
        {
            report = null;

            if (!CanWait)
                return false;

            Coins -= _rules.WaitPrice;
            report = EndDay(null);

            return true;
        }

        internal bool TrySell(int uid, out SaleReport report)
        {
            report = null;
            BagItem item = _bag.Find(candidate => candidate.Uid == uid);

            if (item == null || IsOver)
                return false;

            int gain = PriceOf(item);
            Coins += gain;
            _bag.Remove(item);

            DayReport day = _rules.SaleTakesDay ? EndDay(null) : DayReport.NoDayPassed;

            if (!IsOver && IsStuck)
                Close();

            if (!HasSold)
                FirstSaleDay = Day;

            report = new SaleReport(item, gain, day);

            return true;
        }

        private DayReport EndDay(BagItem bought)
        {
            foreach (BagItem item in _bag)
            {
                if (item != bought)
                    item.Remember(new PricePoint(PriceOf(item), IsFairToday));
            }

            List<AgingEvent> events = PassDay(_bag, bought);
            Day++;
            RollOffers();

            if (Day >= _rules.Days || IsStuck)
                Close();

            return new DayReport(true, bought?.Uid ?? NO_ITEM, events);
        }

        private void Close()
        {
            foreach (BagItem item in _bag)
                ClosingGain += PriceOf(item);

            Coins += ClosingGain;
            _bag.Clear();
            IsOver = true;
        }

        private void RollOffers()
        {
            _offers.Clear();

            int scriptIndex = Day - 1;

            if (scriptIndex < _scriptedOffers.Count && _scriptedOffers[scriptIndex].Items.Count > 0)
            {
                _offers.AddRange(_scriptedOffers[scriptIndex].Items);
                return;
            }

            List<ItemDefinition> pool = new(_shopPool);

            for (int i = 0; i < _rules.OffersPerDay && pool.Count > 0; i++)
            {
                int index = _random.NextIndex(pool.Count);
                _offers.Add(pool[index]);
                pool.RemoveAt(index);
            }
        }

        private List<PricePoint> ForecastOwned(BagItem owned)
        {
            List<BagItem> bag = CloneBag();
            BagItem tracked = bag.Find(item => item.Uid == owned.Uid);
            List<PricePoint> forecast = new() { new PricePoint(PriceOn(tracked, Day), _rules.IsFairDay(Day)) };

            SimulateUntilLastDay(bag, tracked, null, forecast);

            return forecast;
        }

        private List<PricePoint> ForecastPurchase(ItemDefinition offer)
        {
            List<BagItem> bag = CloneBag();
            BagItem tracked = new(FORECAST_UID, offer);
            bag.Add(tracked);

            List<PricePoint> forecast = new();
            SimulateUntilLastDay(bag, tracked, tracked, forecast);

            return forecast;
        }

        private void SimulateUntilLastDay(List<BagItem> bag, BagItem tracked, BagItem bought, List<PricePoint> forecast)
        {
            for (int day = Day; day < _rules.Days; day++)
            {
                PassDay(bag, day == Day ? bought : null);

                int next = day + 1;
                int value = bag.Contains(tracked) ? PriceOn(tracked, next) : 0;
                forecast.Add(new PricePoint(value, _rules.IsFairDay(next)));
            }
        }

        private List<BagItem> CloneBag()
        {
            List<BagItem> clone = new(_bag.Count + 1);

            foreach (BagItem item in _bag)
                clone.Add(item.CloneForForecast());

            return clone;
        }

        private int PriceOn(BagItem item, int day)
        {
            return item.Definition.ValueAt(item.Age) * _rules.PriceMultiplier(day);
        }

        private static List<AgingEvent> PassDay(List<BagItem> bag, BagItem bought)
        {
            int[] steps = new int[bag.Count];

            for (int i = 0; i < bag.Count; i++)
                steps[i] = bag[i] == bought ? 0 : AgeRate(bag[i], bag);

            List<AgingEvent> events = new(bag.Count);

            for (int i = 0; i < bag.Count; i++)
            {
                BagItem item = bag[i];
                int valueBefore = item.Definition.ValueAt(item.Age);
                int stageBefore = item.StageIndex;

                item.Age += steps[i];

                int valueChange = item.Definition.ValueAt(item.Age) - valueBefore;
                events.Add(new AgingEvent(item.Uid, item.Definition, stageBefore, item.StageIndex, valueChange, item.Stage.LeavesBag));
            }

            bag.RemoveAll(item => item.Stage.LeavesBag);

            return events;
        }

        private static int AgeRate(BagItem item, IReadOnlyList<BagItem> bag)
        {
            int rate = 1;
            List<AgingAura> applied = null;

            foreach (BagItem carrier in bag)
            {
                AgingAura aura = carrier.Definition.Aura;

                if (!carrier.CastsAura || !aura.Affects(item.Definition))
                    continue;

                applied ??= new List<AgingAura>();

                if (applied.Contains(aura))
                    continue;

                applied.Add(aura);
                rate *= aura.AgeRate;
            }

            return rate;
        }

        private static int AuraDaysLeft(BagItem item)
        {
            IReadOnlyList<ItemStage> stages = item.Definition.Stages;

            if (!item.CastsAura || stages.Count < 2)
                return 0;

            return stages[1].FromAge - item.Age;
        }

        private static void PeakOf(IReadOnlyList<PricePoint> forecast, int firstDayAhead, out int peakValue, out int peakDaysAhead)
        {
            peakValue = 0;
            peakDaysAhead = 0;

            for (int i = 0; i < forecast.Count; i++)
            {
                if (forecast[i].Value <= peakValue)
                    continue;

                peakValue = forecast[i].Value;
                peakDaysAhead = i + firstDayAhead;
            }
        }
    }
}
