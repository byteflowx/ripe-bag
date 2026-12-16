using App.Scripts.Domain.Items;

namespace App.Scripts.Domain.Runs
{
    public sealed class AgingEvent
    {
        public int Uid { get; }
        public ItemDefinition Item { get; }
        public int FromStage { get; }
        public int ToStage { get; }
        public int ValueChange { get; }
        public bool LeftBag { get; }

        public bool ChangedStage => FromStage != ToStage;

        public AgingEvent(int uid, ItemDefinition item, int fromStage, int toStage, int valueChange, bool leftBag)
        {
            Uid = uid;
            Item = item;
            FromStage = fromStage;
            ToStage = toStage;
            ValueChange = valueChange;
            LeftBag = leftBag;
        }
    }
}
