using UnityEngine;

namespace App.Scripts.Engine.Effects
{
    public sealed class ConfettiComponent : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private ParticleSystem _confetti;

        public Camera Camera => _camera;
        public ParticleSystem Confetti => _confetti;
    }
}
