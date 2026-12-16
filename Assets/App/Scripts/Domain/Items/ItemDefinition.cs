using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace App.Scripts.Domain.Items
{
    [CreateAssetMenu(fileName = "Item", menuName = "Ripe Bag/Item")]
    public sealed class ItemDefinition : ScriptableObject
    {
        [Tooltip("Stable key the collection progress is saved under.")]
        [SerializeField] private string _id;
        [SerializeField] private LocalizedString _title;
        [SerializeField] private LocalizedString _description;
        [SerializeField, Min(0)] private int _price;
        [SerializeField] private List<ItemTag> _tags = new();
        [Tooltip("Changes how fast other items age while this one is in its first stage.")]
        [SerializeField] private AgingAura _aura;
        [Tooltip("Offered by the shop only after the player has finished one run.")]
        [SerializeField] private bool _requiresFinishedRun;
        [Tooltip("Ordered by age. The item enters the first stage the day it is bought.")]
        [SerializeField] private List<ItemStage> _stages = new();

        public string Id => _id;
        public LocalizedString Title => _title;
        public LocalizedString Description => _description;
        public int Price => _price;
        public AgingAura Aura => _aura;
        public bool RequiresFinishedRun => _requiresFinishedRun;
        public IReadOnlyList<ItemStage> Stages => _stages;

        public bool HasTag(ItemTag tag) => _tags.Contains(tag);

        public int StageIndexAt(int age)
        {
            int index = 0;

            for (int i = 0; i < _stages.Count; i++)
            {
                if (age >= _stages[i].FromAge)
                    index = i;
            }

            return index;
        }

        public int ValueAt(int age)
        {
            ItemStage stage = _stages[StageIndexAt(age)];

            return stage.Value + stage.ValuePerDay * (age - stage.FromAge);
        }
    }
}
