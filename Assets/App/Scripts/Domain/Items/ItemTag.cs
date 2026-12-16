using UnityEngine;
using UnityEngine.UIElements;

namespace App.Scripts.Domain.Items
{
    [CreateAssetMenu(fileName = "Tag", menuName = "Ripe Bag/Item Tag")]
    public sealed class ItemTag : ScriptableObject
    {
        [Tooltip("Shown in the shop next to an aura that affects this tag.")]
        [SerializeField] private VectorImage _icon;

        public VectorImage Icon => _icon;
    }
}
