using System.Collections.Generic;
using UnityEngine;

namespace App.Scripts.Domain.Items
{
    [CreateAssetMenu(fileName = "ItemCatalog", menuName = "Ripe Bag/Item Catalog")]
    public sealed class ItemCatalog : ScriptableObject
    {
        [Tooltip("Every item of the game, in the order the collection shows them.")]
        [SerializeField] private List<ItemDefinition> _items = new();

        public IReadOnlyList<ItemDefinition> Items => _items;

        public int HighestStageValue
        {
            get
            {
                int highest = 0;

                foreach (ItemDefinition item in _items)
                {
                    foreach (ItemStage stage in item.Stages)
                        highest = Mathf.Max(highest, stage.Value);
                }

                return highest;
            }
        }
    }
}
