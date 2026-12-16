using System.Threading;
using App.Scripts.Core.Common;
using App.Scripts.Core.Constants;
using App.Scripts.Engine.Addressable;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace App.Scripts.Engine.Audio
{
    public sealed class AudioService : IAudioService
    {
        private readonly IAddressableService _addressables;
        private readonly AudioComponent _audio;

        private AudioLibrary _library;
        private bool _soundsEnabled = true;

        public AudioService(IAddressableService addressables, AudioComponent audio)
        {
            _addressables = addressables;
            _audio = audio;
        }

        public async UniTask InitializeAsync(CancellationToken ct = default)
        {
            _library = await _addressables.Load<AudioLibrary>(AddressableConstants.AUDIO_LIBRARY, ct);
        }

        public void PlaySound(string soundKey)
        {
            if (!_soundsEnabled || !TryFind(soundKey, out Sound sound))
                return;

            AudioSource source = _audio.RentSoundSource();
            source.clip = sound.Clip;
            source.loop = false;
            source.volume = Mathf.Clamp01(Vary(sound.Volume, sound.VolumeVariation));
            source.pitch = Vary(sound.Pitch, sound.PitchVariation);
            source.Play();
        }

        public void SetSoundsEnabled(bool enabled)
        {
            _soundsEnabled = enabled;

            foreach (AudioSource source in _audio.SoundSources)
                source.mute = !enabled;
        }

        private bool TryFind(string soundKey, out Sound sound)
        {
            sound = null;

            if (_library == null)
                return false;

            if (_library.TryGetSound(soundKey, out sound) && sound != null && sound.Clip != null)
                return true;

            Log.Warning($"[AUDIO] no sound behind '{soundKey}' in the audio library");
            return false;
        }

        private static float Vary(float value, float variation)
        {
            return variation > 0f ? value + Random.Range(-variation, variation) : value;
        }
    }
}
