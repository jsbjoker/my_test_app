using Cysharp.Threading.Tasks;
using Modules.AssetProviders;
using UnityEngine;

namespace Modules.UI
{
    public abstract class UIPresenterInitializable
    {
        internal abstract UniTask LoadView(IAssetProvider assetProvider, Transform parent, EAssetKey key);
    }
}