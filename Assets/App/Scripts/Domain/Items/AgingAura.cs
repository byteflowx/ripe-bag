using UnityEngine;
using UnityEngine.Localization;

namespace App.Scripts.Domain.Items
{
    [CreateAssetMenu(fileName = "Aura", menuName = "Ripe Bag/Aging Aura")]
    public sealed class AgingAura : ScriptableObject
    {
        [Tooltip("Stable key the one-time shop hint is saved under.")]
        [SerializeField] private string _id;
        [Tooltip("Only items with this tag are affected. Empty affects every item that does not carry this aura.")]
        [SerializeField] private ItemTag _affectedTag;
        [Tooltip("Days of age an affected item gains per day: 0 freezes it, 2 doubles its pace.")]
        [SerializeField, Min(0)] private int _ageRate;
        [Tooltip("Shown once, the first time the shop offers an item with this aura.")]
        [SerializeField] private LocalizedString _shopHint;

        public string Id => _id;
        public ItemTag AffectedTag => _affectedTag;
        public int AgeRate => _ageRate;
        public LocalizedString ShopHint => _shopHint;

        public bool Affects(ItemDefinition item)
        {
            return item.Aura != this && (_affectedTag == null || item.HasTag(_affectedTag));
        }
    }
}
