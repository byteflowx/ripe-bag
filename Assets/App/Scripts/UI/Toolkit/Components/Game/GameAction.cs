using App.Scripts.Domain.Items;

namespace App.Scripts.UI.Toolkit.Components.Game
{
    public sealed class GameAction
    {
        public GameActionKind Kind { get; }
        public ItemDefinition Item { get; }
        public int Uid { get; }
        public bool IsEnabled { get; }

        public GameAction(GameActionKind kind, ItemDefinition item = null, int uid = 0, bool isEnabled = true)
        {
            Kind = kind;
            Item = item;
            Uid = uid;
            IsEnabled = isEnabled;
        }
    }
}
