using System.Threading;
using App.Scripts.Engine.Audio;
using App.Scripts.UI.Constants;
using App.Scripts.UI.Services.Loader;
using App.Scripts.UI.Services.Theme;
using App.Scripts.UI.Services.UIService;
using Cysharp.Threading.Tasks;
using UnityEngine.UIElements;

namespace App.Scripts.Composition.StateMachine.States
{
    public sealed class CreateUiState : IState, IEnterableAsyncState
    {
        private readonly IUIService _uiService;
        private readonly ILoaderService _loaderService;
        private readonly IThemeService _themeService;
        private readonly IAudioService _audio;

        public CreateUiState(IUIService uiService, ILoaderService loaderService, IThemeService themeService, IAudioService audio)
        {
            _uiService = uiService;
            _loaderService = loaderService;
            _themeService = themeService;
            _audio = audio;
        }

        public async UniTask<Next> EnterAsync(CancellationToken ct = default)
        {
            await UniTask.WhenAll(CreateUiOnceAsync(ct), _audio.InitializeAsync(ct));

            return Next.To<LoadLocalSaveState>();
        }

        private async UniTask CreateUiOnceAsync(CancellationToken ct)
        {
            if (_uiService.Root != null)
                return;

            await _uiService.InitializeAsync(ct);
            _themeService.Initialize();

            VisualElement loaderContainer = _uiService.Root.Q<VisualElement>(UxmlContainerNames.LOADER);
            _loaderService.Initialize(loaderContainer);
        }
    }
}
