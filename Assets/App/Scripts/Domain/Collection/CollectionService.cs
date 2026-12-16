using System.Collections.Generic;
using System.Threading;
using App.Scripts.Core.Common;
using App.Scripts.Core.Constants;
using App.Scripts.Domain.Content;
using App.Scripts.Domain.Items;
using App.Scripts.Engine.LocalStorage;
using Cysharp.Threading.Tasks;
using R3;

namespace App.Scripts.Domain.Collection
{
    public sealed class CollectionService : ICollectionService
    {
        private readonly ILocalStorageService _localStorage;
        private readonly IGameContentService _content;
        private readonly HashSet<string> _discovered = new();

        public CollectionService(ILocalStorageService localStorage, IGameContentService content)
        {
            _localStorage = localStorage;
            _content = content;
        }

        public int DiscoveredCount => CountStages(true);
        public int TotalCount => CountStages(false);

        public async UniTask LoadAsync(CancellationToken ct = default)
        {
            Result<CollectionModel> result = await _localStorage.LoadAsync(LocalStorageConstants.COLLECTION_KEY, CollectionModel.Parse, null, ct);

            if (result.IsFailure)
                Log.Warning($"[COLLECTION] load failed, starting empty: {result.Error.Code}");

            _discovered.Clear();

            if (result is { IsSuccess: true, Value: not null })
                _discovered.UnionWith(result.Value.Discovered);
        }

        public bool IsDiscovered(ItemDefinition item, int stageIndex)
        {
            return _discovered.Contains(KeyOf(item, stageIndex));
        }

        public void Discover(ItemDefinition item, int stageIndex)
        {
            if (_discovered.Add(KeyOf(item, stageIndex)))
                SaveAsync().Forget();
        }

        public void ForgetAll()
        {
            _discovered.Clear();
            SaveAsync().Forget();
        }

        private int CountStages(bool discoveredOnly)
        {
            int count = 0;

            foreach (ItemDefinition item in _content.Catalog.Items)
            {
                for (int stage = 0; stage < item.Stages.Count; stage++)
                {
                    if (item.Stages[stage].LeavesBag)
                        continue;

                    if (!discoveredOnly || IsDiscovered(item, stage))
                        count++;
                }
            }

            return count;
        }

        private async UniTaskVoid SaveAsync()
        {
            Result<Unit> result = await _localStorage.SaveAsync(LocalStorageConstants.COLLECTION_KEY, new CollectionModel(_discovered).ToJson());

            if (result.IsFailure)
                Log.Warning($"[COLLECTION] save failed: {result.Error.Code}");
        }

        private static string KeyOf(ItemDefinition item, int stageIndex) => $"{item.Id}:{stageIndex}";
    }
}
