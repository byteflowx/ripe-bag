using System;
using App.Scripts.Core.Common;
using App.Scripts.Core.Enums;
using App.Scripts.Engine.Localization;
using App.Scripts.Engine.Time;
using App.Scripts.UI.Toolkit.Components;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Services.Loader
{
    public sealed class LoaderService : ILoaderService, IDisposable
    {
        private readonly IUnityTimeService _timeService;
        private readonly ILocalizationService _localization;

        private LoaderView _loaderView;

        public LoaderService(IUnityTimeService timeService, ILocalizationService localization)
        {
            _timeService = timeService;
            _localization = localization;
        }

        public void Initialize(VisualElement loaderContainer)
        {
            if (_loaderView != null)
            {
                Log.Warning("LoaderService already initialized");
                return;
            }

            _loaderView = new LoaderView(loaderContainer, _timeService, _localization);
            Log.Info("LoaderService initialized");
        }

        public void Show(LoaderMoment moment)
        {
            _loaderView?.Show(moment);
        }

        public void Hide()
        {
            _loaderView?.Hide();
        }

        public void Dispose()
        {
            _loaderView?.Dispose();
            _loaderView = null;
        }
    }
}
