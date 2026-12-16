using System.Threading;
using App.Scripts.AppFlow;
using App.Scripts.Composition.StateMachine;
using App.Scripts.Composition.StateMachine.States;
using App.Scripts.Engine.Web;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace App.Scripts.Composition.Flow
{
    public sealed class AppFlowService : IAppFlowService
    {
        private readonly AppStateMachine _stateMachine;
        private bool _booted;
        private UniTaskCompletionSource _restart = new();

        public AppFlowService(AppStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public async UniTask BootAsync(CancellationToken ct = default)
        {
            if (_booted)
                return;

            _booted = true;

            try
            {
                await _stateMachine.SwitchStateAsync<CreateUiState>(ct);
            }
            catch
            {
                _booted = false;
                throw;
            }
        }

        public void Restart()
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer)
                WebPage.Reload();
            else
                _restart.TrySetResult();
        }

        internal async UniTask WaitForRestartAsync(CancellationToken ct)
        {
            await _restart.Task.AttachExternalCancellation(ct);
            _restart = new UniTaskCompletionSource();
        }
    }
}
