using System.Threading;
using Cysharp.Threading.Tasks;

namespace App.Scripts.Domain.Progress
{
    public interface IProgressService
    {
        bool HasFinishedRun { get; }

        UniTask LoadAsync(CancellationToken ct = default);
        void MarkRunFinished();
    }
}
