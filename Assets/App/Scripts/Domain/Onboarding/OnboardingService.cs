using System.Collections.Generic;
using System.Threading;
using App.Scripts.Core.Common;
using App.Scripts.Core.Constants;
using App.Scripts.Engine.LocalStorage;
using Cysharp.Threading.Tasks;
using R3;

namespace App.Scripts.Domain.Onboarding
{
    public sealed class OnboardingService : IOnboardingService
    {
        private readonly ILocalStorageService _localStorage;
        private readonly HashSet<string> _shownHints = new();

        public bool IsTutorialDone { get; private set; }

        public OnboardingService(ILocalStorageService localStorage)
        {
            _localStorage = localStorage;
        }

        public async UniTask LoadAsync(CancellationToken ct = default)
        {
            Result<OnboardingModel> result = await _localStorage.LoadAsync(LocalStorageConstants.ONBOARDING_KEY, OnboardingModel.Parse, null, ct);

            if (result.IsFailure)
                Log.Warning($"[ONBOARDING] load failed, assuming first run: {result.Error.Code}");

            _shownHints.Clear();

            if (result is not { IsSuccess: true, Value: not null })
                return;

            IsTutorialDone = result.Value.TutorialDone;
            _shownHints.UnionWith(result.Value.ShownHints);
        }

        public void CompleteTutorial()
        {
            if (IsTutorialDone)
                return;

            IsTutorialDone = true;
            SaveAsync().Forget();
        }

        public bool WasHintShown(string hintId) => _shownHints.Contains(hintId);

        public void MarkHintShown(string hintId)
        {
            if (_shownHints.Add(hintId))
                SaveAsync().Forget();
        }

        public void ForgetHints(IEnumerable<string> hintIds)
        {
            _shownHints.ExceptWith(hintIds);
            SaveAsync().Forget();
        }

        private async UniTaskVoid SaveAsync()
        {
            Result<Unit> result = await _localStorage.SaveAsync(LocalStorageConstants.ONBOARDING_KEY, new OnboardingModel(IsTutorialDone, _shownHints).ToJson());

            if (result.IsFailure)
                Log.Warning($"[ONBOARDING] save failed: {result.Error.Code}");
        }
    }
}
