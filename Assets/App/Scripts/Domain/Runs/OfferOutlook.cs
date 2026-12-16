using System.Collections.Generic;
using App.Scripts.Domain.Items;

namespace App.Scripts.Domain.Runs
{
    public sealed class OfferOutlook
    {
        public ItemDefinition Item { get; }
        public IReadOnlyList<PricePoint> Forecast { get; }
        public int PeakValue { get; }
        public PurchaseBlock Block { get; }

        public bool CanBuy => Block == PurchaseBlock.None;

        public OfferOutlook(ItemDefinition item, IReadOnlyList<PricePoint> forecast, int peakValue, PurchaseBlock block)
        {
            Item = item;
            Forecast = forecast;
            PeakValue = peakValue;
            Block = block;
        }
    }
}
