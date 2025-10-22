using UnityEngine;

namespace Modules.AssetProviders
{
    [CreateAssetMenu(menuName = "Settings/AssetProvider/" + nameof(DirectAssetRoster), fileName = nameof(DirectAssetRoster))]
    public class DirectAssetRoster : AssetsRoster<GameObjectAsset, SpriteAsset>{}
}