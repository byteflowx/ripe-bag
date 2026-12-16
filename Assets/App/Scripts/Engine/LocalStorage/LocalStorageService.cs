using System;
using System.Threading;
using App.Scripts.Core.Common;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;

namespace App.Scripts.Engine.LocalStorage
{
    public sealed class LocalStorageService : ILocalStorageService
    {
        public UniTask<Result<Unit>> SaveAsync(string key, string json, CancellationToken ct = default)
        {
            try
            {
                PlayerPrefs.SetString(key, json);
                PlayerPrefs.Save();
                Log.Info($"Saved: {key}");
                return UniTask.FromResult(ServiceResult.Success());
            }
            catch (Exception ex)
            {
                return UniTask.FromResult(Result<Unit>.Failure(LocalStorageErrors.WriteFailed.With(ex)));
            }
        }

        public UniTask<Result<T>> LoadAsync<T>(string key, Func<string, T> parse, T defaultValue = default, CancellationToken ct = default)
        {
            if (!PlayerPrefs.HasKey(key))
            {
                Log.Info($"Key not found: {key}");
                return UniTask.FromResult(ServiceResult.Success(defaultValue));
            }

            try
            {
                T result = parse(PlayerPrefs.GetString(key));
                return UniTask.FromResult(ServiceResult.Success(result));
            }
            catch (Exception ex)
            {
                return UniTask.FromResult(Result<T>.Failure(LocalStorageErrors.ReadFailed.With(ex)));
            }
        }

    }
}