using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace App.Scripts.Engine.Effects
{
    public sealed class ConfettiService : IConfettiService, IDisposable
    {
        private const int TEXTURE_SIZE = 1024;
        private const int DEPTH_BITS = 16;

        private readonly ConfettiComponent _component;

        private RenderTexture _texture;

        public ConfettiService(ConfettiComponent component)
        {
            _component = component;
        }

        public RenderTexture Play()
        {
            if (_texture == null)
            {
                _texture = new RenderTexture(TEXTURE_SIZE, TEXTURE_SIZE, DEPTH_BITS, RenderTextureFormat.ARGB32);
                _component.Camera.targetTexture = _texture;
            }

            _component.Camera.enabled = true;
            _component.Confetti.Clear(true);
            _component.Confetti.Play(true);

            return _texture;
        }

        public void Stop()
        {
            _component.Confetti.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            _component.Camera.enabled = false;
        }

        public void Dispose()
        {
            if (_texture != null)
                Object.Destroy(_texture);
        }
    }
}
