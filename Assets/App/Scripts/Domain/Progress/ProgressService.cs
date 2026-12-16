using System.Threading;
using App.Scripts.Core.Common;
using App.Scripts.Core.Constants;
using App.Scripts.Engine.LocalStorage;
using Cysharp.Threading.Tasks;
using R3;

namespace App.Scripts.Domain.Progress
{
    public sealed class ProgressService : IProgressService
    {
        private readonly ILocalStorageService _localStorage;

        public bool HasFinishedRun { get; private set; }

        public ProgressService(ILocalStorageService localStorage)
        {
            _localStorage = localStorage;
        }

        public async UniTask LoadAsync(CancellationToken ct = default)
        {
            Result<ProgressModel> result = await _localStorage.LoadAsync(LocalStorageConstants.PROGRESS_KEY, ProgressModel.Parse, null, ct);

            if (result.IsFailure)
                Log.Warning($"[PROGRESS] load failed, starting fresh: {result.Error.Code}");

            HasFinishedRun = result is { IsSuccess: true, Value: { HasFinishedRun: true } };
        }

        public void MarkRunFinished()
        {
            if (HasFinishedRun)
                return;

            HasFinishedRun = true;
            SaveAsync().Forget();
        }

        private async UniTaskVoid SaveAsync()
        {
            Result<Unit> result = await _localStorage.SaveAsync(LocalStorageConstants.PROGRESS_KEY, new ProgressModel(HasFinishedRun).ToJson());

            if (result.IsFailure)
                Log.Warning($"[PROGRESS] save failed: {result.Error.Code}");
        }
    }
}
