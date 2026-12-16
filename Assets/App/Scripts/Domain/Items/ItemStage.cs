using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace App.Scripts.Domain.Items
{
    [Serializable]
    public sealed class ItemStage
    {
        [SerializeField] private string _label;
        [Tooltip("Age in days at which the item reaches this stage.")]
        [SerializeField, Min(0)] private int _fromAge;
        [Tooltip("Sale price on an ordinary day.")]
        [SerializeField, Min(0)] private int _value;
        [Tooltip("Added to the price for every day spent in this stage.")]
        [SerializeField] private int _valuePerDay;
        [Tooltip("The item leaves the bag when it reaches this stage.")]
        [SerializeField] private bool _leavesBag;
        [SerializeField] private VectorImage _icon;

        public string Label => _label;
        public int FromAge => _fromAge;
        public int Value => _value;
        public int ValuePerDay => _valuePerDay;
        public bool LeavesBag => _leavesBag;
        public VectorImage Icon => _icon;
    }
}
