using UnityEngine;

namespace Modules.AssetProviders
{
    [CreateAssetMenu(menuName = "Settings/AssetProvider/" + nameof(AddressableAssetRoster), fileName = nameof(AddressableAssetRoster))]
    public class AddressableAssetRoster : AssetsRoster<AddressableGameObjectAsset, AddressableSpriteAsset>
    {
        
    }
}