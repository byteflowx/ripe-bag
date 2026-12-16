namespace App.Scripts.Domain.Runs
{
    public sealed class PricePoint
    {
        public int Value { get; }
        public bool IsFairDay { get; }

        public PricePoint(int value, bool isFairDay)
        {
            Value = value;
            IsFairDay = isFairDay;
        }
    }
}
