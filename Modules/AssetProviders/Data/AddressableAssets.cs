using System;
using UnityEngine.AddressableAssets;

namespace Modules.AssetProviders
{
    [Serializable]
    public class AddressableGameObjectAsset : AssetValue<AssetReferenceGameObject, EAssetCategory>{}
    
    [Serializable]
    public class AddressableSpriteAsset : AssetValue<AssetReferenceSprite, ESpriteCategory>{}
}