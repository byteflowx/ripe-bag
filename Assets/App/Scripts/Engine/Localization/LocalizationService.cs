using System.Threading;
using App.Scripts.Core.Constants;
using Cysharp.Threading.Tasks;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace App.Scripts.Engine.Localization
{
    public sealed class LocalizationService : ILocalizationService
    {
        private StringTable _textTable;

        public async UniTask InitializeAsync(CancellationToken ct = default)
        {
            await LocalizationSettings.InitializationOperation.ToUniTask(cancellationToken: ct);

            _textTable = await LoadTableAsync(LocalizationConstants.TEXT_TABLE_ID, ct);
            await LoadTableAsync(LocalizationConstants.ITEMS_TABLE_ID, ct);
        }

        public string GetString(string key)
        {
            StringTableEntry entry = _textTable != null ? _textTable.GetEntry(key) : null;

            return entry != null ? entry.GetLocalizedString() : key;
        }

        public string Format(string key, object argument)
        {
            return string.Format(GetString(key), argument);
        }

        private static async UniTask<StringTable> LoadTableAsync(string tableId, CancellationToken ct)
        {
            return await LocalizationSettings.StringDatabase
                .GetTableAsync(tableId)
                .ToUniTask(cancellationToken: ct);
        }
    }
}
