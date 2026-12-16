using System.Threading;
using Cysharp.Threading.Tasks;

namespace App.Scripts.Engine.Localization
{
    public interface ILocalizationService
    {
        UniTask InitializeAsync(CancellationToken ct = default);
        string GetString(string key);
        string Format(string key, object argument);
    }
}
