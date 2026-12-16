using System.Threading;
using App.Scripts.Core.Constants;
using App.Scripts.Domain.Items;
using App.Scripts.Domain.Runs;
using App.Scripts.Engine.Addressable;
using Cysharp.Threading.Tasks;

namespace App.Scripts.Domain.Content
{
    public sealed class GameContentService : IGameContentService
    {
        private readonly IAddressableService _addressables;

        private GameContent _content;

        public RunRules Rules => _content.Rules;
        public ItemCatalog Catalog => _content.Catalog;

        public GameContentService(IAddressableService addressables)
        {
            _addressables = addressables;
        }

        public async UniTask LoadAsync(CancellationToken ct = default)
        {
            _content = await _addressables.Load<GameContent>(AddressableConstants.GAME_CONTENT, ct);
        }
    }
}
