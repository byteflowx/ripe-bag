using System.Collections.Generic;
using UnityEngine;

namespace App.Scripts.Domain.Runs
{
    [CreateAssetMenu(fileName = "RunRules", menuName = "Ripe Bag/Run Rules")]
    public sealed class RunRules : ScriptableObject
    {
        [SerializeField, Min(1)] private int _days = 15;
        [SerializeField, Min(1)] private int _bagSlots = 6;
        [SerializeField, Min(0)] private int _startCoins = 15;
        [SerializeField, Min(1)] private int _offersPerDay = 3;
        [Tooltip("Coins paid to skip a day.")]
        [SerializeField, Min(0)] private int _waitPrice = 1;
        [SerializeField] private bool _saleTakesDay = true;
        [Tooltip("Every N-th day is a fair day.")]
        [SerializeField, Min(1)] private int _fairEvery = 5;
        [SerializeField, Min(1)] private int _fairMultiplier = 2;
        [Tooltip("Coins needed for each star, ascending.")]
        [SerializeField] private List<int> _starThresholds = new() { 70, 110, 160 };
        [Tooltip("Fixed shop offers for the first days of the tutorial run.")]
        [SerializeField] private List<ScriptedOffers> _tutorialOffers = new();

        public int Days => _days;
        public int BagSlots => _bagSlots;
        public int StartCoins => _startCoins;
        public int OffersPerDay => _offersPerDay;
        public int WaitPrice => _waitPrice;
        public bool SaleTakesDay => _saleTakesDay;
        public int FairMultiplier => _fairMultiplier;
        public IReadOnlyList<int> StarThresholds => _starThresholds;
        public IReadOnlyList<ScriptedOffers> TutorialOffers => _tutorialOffers;
        public int TopStarThreshold => _starThresholds.Count > 0 ? _starThresholds[_starThresholds.Count - 1] : 0;

        public bool IsFairDay(int day) => day % _fairEvery == 0;

        public int PriceMultiplier(int day) => IsFairDay(day) ? _fairMultiplier : 1;
    }
}
