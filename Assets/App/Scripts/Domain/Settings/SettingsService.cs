using System;
using System.Threading;
using App.Scripts.Core.Common;
using App.Scripts.Core.Constants;
using App.Scripts.Engine.Audio;
using App.Scripts.Engine.LocalStorage;
using Cysharp.Threading.Tasks;
using R3;

namespace App.Scripts.Domain.Settings
{
    public sealed class SettingsService : ISettingsService, IDisposable
    {
        private readonly ReactiveProperty<bool> _isSoundOn = new(true);
        private readonly ILocalStorageService _localStorage;
        private readonly IAudioService _audio;

        public ReadOnlyReactiveProperty<bool> IsSoundOn => _isSoundOn;

        public SettingsService(ILocalStorageService localStorage, IAudioService audio)
        {
            _localStorage = localStorage;
            _audio = audio;
        }

        public async UniTask LoadAsync(CancellationToken ct = default)
        {
            Result<SettingsModel> result = await _localStorage.LoadAsync(LocalStorageConstants.SETTINGS_KEY, SettingsModel.Parse, new SettingsModel(true), ct);

            if (result.IsFailure)
                Log.Warning($"[SETTINGS] load failed, using defaults: {result.Error.Code}");

            Apply(result.IsFailure || result.Value.IsSoundOn);
        }

        public void SetSoundOn(bool on)
        {
            Apply(on);
            SaveAsync().Forget();
        }

        private void Apply(bool on)
        {
            _isSoundOn.Value = on;
            _audio.SetSoundsEnabled(on);
        }

        private async UniTaskVoid SaveAsync()
        {
            Result<Unit> result = await _localStorage.SaveAsync(LocalStorageConstants.SETTINGS_KEY, new SettingsModel(_isSoundOn.CurrentValue).ToJson());

            if (result.IsFailure)
                Log.Warning($"[SETTINGS] save failed: {result.Error.Code}");
        }

        public void Dispose()
        {
            _isSoundOn.Dispose();
        }
    }
}
