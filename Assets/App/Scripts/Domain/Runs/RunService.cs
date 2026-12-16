using System;
using System.Collections.Generic;
using App.Scripts.Domain.Collection;
using App.Scripts.Domain.Content;
using App.Scripts.Domain.Items;
using App.Scripts.Domain.Progress;
using R3;
using Random = UnityEngine.Random;

namespace App.Scripts.Domain.Runs
{
    public sealed class RunService : IRunService
    {
        private readonly IGameContentService _content;
        private readonly ICollectionService _collection;
        private readonly IProgressService _progress;
        private readonly Subject<Run> _started = new();

        public Run Current { get; private set; }
        public Observable<Run> Started => _started;

        public RunService(IGameContentService content, ICollectionService collection, IProgressService progress)
        {
            _content = content;
            _collection = collection;
            _progress = progress;
        }

        public void StartNew(bool withTutorialOffers)
        {
            RunRules rules = _content.Rules;
            bool advancedItemsUnlocked = !withTutorialOffers && _progress.HasFinishedRun;
            List<ItemDefinition> shopPool = new();

            foreach (ItemDefinition item in _content.Catalog.Items)
            {
                if (advancedItemsUnlocked || !item.RequiresFinishedRun)
                    shopPool.Add(item);
            }

            IReadOnlyList<ScriptedOffers> scriptedOffers = withTutorialOffers ? rules.TutorialOffers : Array.Empty<ScriptedOffers>();

            Current = new Run(rules, shopPool, scriptedOffers, Random.Range(int.MinValue, int.MaxValue));
            _started.OnNext(Current);
        }

        public bool TryBuy(ItemDefinition item, out DayReport report)
        {
            if (!Current.TryBuy(item, out report))
                return false;

            _collection.Discover(item, 0);
            Record(report);

            return true;
        }

        public bool TryWait(out DayReport report)
        {
            if (!Current.TryWait(out report))
                return false;

            Record(report);

            return true;
        }

        public bool TrySell(int uid, out SaleReport report)
        {
            if (!Current.TrySell(uid, out report))
                return false;

            Record(report.Day);

            return true;
        }

        private void Record(DayReport report)
        {
            if (Current.IsOver)
                _progress.MarkRunFinished();

            foreach (AgingEvent change in report.Events)
            {
                if (change.Uid == report.BoughtUid)
                    continue;

                for (int stage = change.FromStage + 1; stage <= change.ToStage; stage++)
                {
                    if (!change.Item.Stages[stage].LeavesBag)
                        _collection.Discover(change.Item, stage);
                }
            }
        }
    }
}
