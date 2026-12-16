using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace App.Scripts.Domain.Onboarding
{
    public interface IOnboardingService
    {
        bool IsTutorialDone { get; }

        UniTask LoadAsync(CancellationToken ct = default);
        void CompleteTutorial();
        bool WasHintShown(string hintId);
        void MarkHintShown(string hintId);
        void ForgetHints(IEnumerable<string> hintIds);
    }
}
