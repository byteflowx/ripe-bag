using System.Threading;
using Cysharp.Threading.Tasks;
using R3;

namespace App.Scripts.Domain.Settings
{
    public interface ISettingsService
    {
        ReadOnlyReactiveProperty<bool> IsSoundOn { get; }

        UniTask LoadAsync(CancellationToken ct = default);
        void SetSoundOn(bool on);
    }
}
