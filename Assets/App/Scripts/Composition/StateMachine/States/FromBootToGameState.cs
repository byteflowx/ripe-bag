using System.Threading;
using App.Scripts.Core.Constants;
using App.Scripts.Engine.SceneLoader;
using Cysharp.Threading.Tasks;

namespace App.Scripts.Composition.StateMachine.States
{
    public sealed class FromBootToGameState : IState, IEnterableAsyncState
    {
        private readonly ISceneLoaderService _sceneLoader;

        public FromBootToGameState(ISceneLoaderService sceneLoader)
        {
            _sceneLoader = sceneLoader;
        }

        public async UniTask<Next> EnterAsync(CancellationToken ct = default)
        {
            await _sceneLoader.LoadAsync(SceneName.GAMEPLAY_SCENE_NAME, ct);

            return Next.To<GameState>();
        }
    }
}
