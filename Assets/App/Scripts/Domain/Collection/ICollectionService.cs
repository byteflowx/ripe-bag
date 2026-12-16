using System.Threading;
using App.Scripts.Domain.Items;
using Cysharp.Threading.Tasks;

namespace App.Scripts.Domain.Collection
{
    public interface ICollectionService
    {
        int DiscoveredCount { get; }
        int TotalCount { get; }

        UniTask LoadAsync(CancellationToken ct = default);
        bool IsDiscovered(ItemDefinition item, int stageIndex);
        void Discover(ItemDefinition item, int stageIndex);
        void ForgetAll();
    }
}
