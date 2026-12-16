using UnityEngine;

namespace App.Scripts.Engine.Effects
{
    public interface IConfettiService
    {
        RenderTexture Play();
        void Stop();
    }
}
