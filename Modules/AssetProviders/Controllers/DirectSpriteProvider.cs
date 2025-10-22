using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Modules.AssetProviders
{
    internal class DirectSpriteProvider : ISpriteProvider
    {
        private readonly DirectAssetRoster _roster;

        public DirectSpriteProvider(DirectAssetRoster roster)
        {
            _roster = roster;
        }

        public UniTask InitializeAsync(CancellationToken token = default) => UniTask.CompletedTask;

        public UniTask<Sprite> ProvideSpriteAsync(ESpriteKey spriteKey)
        {
            if (_roster.Sprites.ContainsKey(spriteKey))
            {
                return UniTask.FromResult(_roster.Sprites[spriteKey].Value);
            }
            throw new KeyNotFoundException($"$Cannot find sprite: {spriteKey.ToString()}");
        }

        public UniTask<IEnumerable<Sprite>> ProvideSpriteCategoryAsync(ESpriteCategory spriteCategory)
        {
            var sprites = _roster.Sprites.
                Where(x => x.Value.Category == spriteCategory).
                Select(x => x.Value.Value);
            return UniTask.FromResult(sprites);
        }
    }
}