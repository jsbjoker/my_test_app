using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Modules.Contexts;
using UnityEngine;

namespace Modules.AssetProviders
{
    public interface ISpriteProvider : IContextInitializable
    {
        UniTask<Sprite> ProvideSpriteAsync(ESpriteKey spriteKey);
        UniTask<IEnumerable<Sprite>> ProvideSpriteCategoryAsync(ESpriteCategory spriteCategory);
    }
}