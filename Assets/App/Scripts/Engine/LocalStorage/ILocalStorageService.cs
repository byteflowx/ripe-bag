using System;
using System.Threading;
using App.Scripts.Core.Common;
using Cysharp.Threading.Tasks;
using R3;

namespace App.Scripts.Engine.LocalStorage
{
    public interface ILocalStorageService
    {
        UniTask<Result<Unit>> SaveAsync(string key, string json, CancellationToken ct = default);
        UniTask<Result<T>> LoadAsync<T>(string key, Func<string, T> parse, T defaultValue = default, CancellationToken ct = default);
    }
}
