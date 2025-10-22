using System;
using UnityEngine;

namespace Modules.AssetProviders
{
    [Serializable]
    public class GameObjectAsset : AssetValue<GameObject, EAssetCategory>{}
    
    [Serializable]
    public class SpriteAsset : AssetValue<Sprite, ESpriteCategory>{}
}