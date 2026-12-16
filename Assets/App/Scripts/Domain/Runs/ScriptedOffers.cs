using System;
using System.Collections.Generic;
using App.Scripts.Domain.Items;
using UnityEngine;

namespace App.Scripts.Domain.Runs
{
    [Serializable]
    public sealed class ScriptedOffers
    {
        [SerializeField] private List<ItemDefinition> _items = new();

        public IReadOnlyList<ItemDefinition> Items => _items;
    }
}
