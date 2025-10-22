using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Modules.AssetProviders
{
    public interface IAssetProvider
    {
        UniTask<IPrefabProvider<T>> GetPrefabProviderAsync<T>(EAssetKey key) where T : Component;
        UniTask ReleaseAssetAsync(EAssetKey key);
    }
}