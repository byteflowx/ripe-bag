using App.Scripts.Domain.Items;
using App.Scripts.Domain.Runs;
using UnityEngine;

namespace App.Scripts.Domain.Content
{
    [CreateAssetMenu(fileName = "GameContent", menuName = "Ripe Bag/Game Content")]
    public sealed class GameContent : ScriptableObject
    {
        [SerializeField] private RunRules _rules;
        [SerializeField] private ItemCatalog _catalog;

        public RunRules Rules => _rules;
        public ItemCatalog Catalog => _catalog;
    }
}
