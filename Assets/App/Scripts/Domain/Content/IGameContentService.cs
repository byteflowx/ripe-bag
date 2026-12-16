using System.Threading;
using App.Scripts.Domain.Items;
using App.Scripts.Domain.Runs;
using Cysharp.Threading.Tasks;

namespace App.Scripts.Domain.Content
{
    public interface IGameContentService
    {
        RunRules Rules { get; }
        ItemCatalog Catalog { get; }

        UniTask LoadAsync(CancellationToken ct = default);
    }
}
