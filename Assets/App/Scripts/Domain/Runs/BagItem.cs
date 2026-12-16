using System.Collections.Generic;
using App.Scripts.Domain.Items;

namespace App.Scripts.Domain.Runs
{
    public sealed class BagItem
    {
        private readonly List<PricePoint> _history = new();

        public int Uid { get; }
        public ItemDefinition Definition { get; }
        public int Age { get; internal set; }
        public IReadOnlyList<PricePoint> History => _history;

        public int StageIndex => Definition.StageIndexAt(Age);
        public ItemStage Stage => Definition.Stages[StageIndex];
        public bool CastsAura => Definition.Aura != null && StageIndex == 0;

        internal BagItem(int uid, ItemDefinition definition, int age = 0)
        {
            Uid = uid;
            Definition = definition;
            Age = age;
        }

        internal void Remember(PricePoint price) => _history.Add(price);

        internal BagItem CloneForForecast() => new(Uid, Definition, Age);
    }
}
