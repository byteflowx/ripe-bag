using System.Threading;
using App.Scripts.Core.Enums;
using App.Scripts.Domain.Collection;
using App.Scripts.Domain.Content;
using App.Scripts.Domain.Onboarding;
using App.Scripts.Domain.Progress;
using App.Scripts.Domain.Settings;
using App.Scripts.Engine.Localization;
using App.Scripts.UI.Services.Loader;
using Cysharp.Threading.Tasks;

namespace App.Scripts.Composition.StateMachine.States
{
    public sealed class LoadLocalSaveState : IState, IEnterableAsyncState
    {
        private readonly ILocalizationService _localization;
        private readonly ILoaderService _loader;
        private readonly IGameContentService _content;
        private readonly ISettingsService _settings;
        private readonly IOnboardingService _onboarding;
        private readonly ICollectionService _collection;
        private readonly IProgressService _progress;

        public LoadLocalSaveState(ILocalizationService localization, ILoaderService loader, IGameContentService content, ISettingsService settings, IOnboardingService onboarding, ICollectionService collection, IProgressService progress)
        {
            _localization = localization;
            _loader = loader;
            _content = content;
            _settings = settings;
            _onboarding = onboarding;
            _collection = collection;
            _progress = progress;
        }

        public async UniTask<Next> EnterAsync(CancellationToken ct = default)
        {
            await _localization.InitializeAsync(ct);

            _loader.Show(LoaderMoment.Boot);

            await _content.LoadAsync(ct);
            await _settings.LoadAsync(ct);
            await _onboarding.LoadAsync(ct);
            await _collection.LoadAsync(ct);
            await _progress.LoadAsync(ct);

            return Next.To<FromBootToGameState>();
        }
    }
}
