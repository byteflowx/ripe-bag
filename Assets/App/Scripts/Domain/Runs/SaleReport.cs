namespace App.Scripts.Domain.Runs
{
    public sealed class SaleReport
    {
        public BagItem Item { get; }
        public int Gain { get; }
        public DayReport Day { get; }

        public SaleReport(BagItem item, int gain, DayReport day)
        {
            Item = item;
            Gain = gain;
            Day = day;
        }
    }
}
