using System.Threading;
using App.Scripts.UI.Services.Loader;
using App.Scripts.UI.Services.UIService;
using App.Scripts.UI.Toolkit.Screens;
using Cysharp.Threading.Tasks;

namespace App.Scripts.Composition.StateMachine.States
{
    public sealed class GameState : IState, IEnterableAsyncState
    {
        private readonly IUIService _uiService;
        private readonly ILoaderService _loader;

        public GameState(IUIService uiService, ILoaderService loader)
        {
            _uiService = uiService;
            _loader = loader;
        }

        public async UniTask<Next> EnterAsync(CancellationToken ct = default)
        {
            await _uiService.ShowScreenAsync<GameScreen>(ct);

            _loader.Hide();

            return Next.None;
        }
    }
}
