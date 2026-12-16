namespace App.Scripts.Domain.Runs
{
    internal sealed class SeededRandom
    {
        private const uint INCREMENT = 0x6D2B79F5;
        private const double RANGE = 4294967296.0;

        private uint _state;

        public SeededRandom(int seed)
        {
            _state = unchecked((uint)seed);
        }

        public int NextIndex(int count)
        {
            return (int)(NextUnit() * count);
        }

        private double NextUnit()
        {
            unchecked
            {
                _state += INCREMENT;
                uint mixed = (_state ^ (_state >> 15)) * (1u | _state);
                mixed = (mixed + (mixed ^ (mixed >> 7)) * (61u | mixed)) ^ mixed;

                return (mixed ^ (mixed >> 14)) / RANGE;
            }
        }
    }
}
