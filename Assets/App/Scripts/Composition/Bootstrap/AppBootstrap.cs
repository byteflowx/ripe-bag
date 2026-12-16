using System;
using System.Threading;
using App.Scripts.Composition.Flow;
using App.Scripts.Core.Common;
using App.Scripts.UI.Services.Loader;
using App.Scripts.UI.Services.UIService;
using App.Scripts.UI.Toolkit.Popups;
using Cysharp.Threading.Tasks;
using VContainer.Unity;

namespace App.Scripts.Composition.Bootstrap
{
    public sealed class AppBootstrap : IAsyncStartable
    {
        private readonly AppFlowService _appFlow;
        private readonly ILoaderService _loaderService;
        private readonly IUIService _uiService;

        public AppBootstrap(AppFlowService appFlow, ILoaderService loaderService, IUIService uiService)
        {
            _appFlow = appFlow;
            _loaderService = loaderService;
            _uiService = uiService;
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                while (!await TryBootAsync(cancellation))
                {
                    await _appFlow.WaitForRestartAsync(cancellation);
                    _uiService.ClosePopup<BootstrapErrorPopup>();
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        private async UniTask<bool> TryBootAsync(CancellationToken cancellation)
        {
            try
            {
                await _appFlow.BootAsync(cancellation);
                return true;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                Log.Exception(exception);
                _loaderService.Hide();

                if (_uiService.Root != null)
                    await _uiService.ShowPopupAsync<BootstrapErrorPopup>(cancellation);

                return false;
            }
        }
    }
}
