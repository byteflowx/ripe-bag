using System.Collections.Generic;

namespace App.Scripts.Domain.Runs
{
    public sealed class ItemOutlook
    {
        public BagItem Item { get; }
        public int Price { get; }
        public IReadOnlyList<PricePoint> Forecast { get; }
        public int PeakValue { get; }
        public int PeakDaysAhead { get; }
        public int AgeRate { get; }
        public int AuraDaysLeft { get; }

        public bool CastsAura => AuraDaysLeft > 0;
        public bool IsBestDayToSell => !CastsAura && PeakValue > 0 && PeakDaysAhead == 0;
        public bool IsWorthless => !CastsAura && PeakValue == 0;

        public ItemOutlook(BagItem item, int price, IReadOnlyList<PricePoint> forecast, int peakValue, int peakDaysAhead, int ageRate, int auraDaysLeft)
        {
            Item = item;
            Price = price;
            Forecast = forecast;
            PeakValue = peakValue;
            PeakDaysAhead = peakDaysAhead;
            AgeRate = ageRate;
            AuraDaysLeft = auraDaysLeft;
        }
    }
}
