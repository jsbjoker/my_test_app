using UnityEngine;
using Zenject;

namespace Modules.AssetProviders
{
    public class AssetProviderInstaller : MonoInstaller
    {
        [SerializeField] private DirectAssetRoster _roster;
        
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<DirectAssetProvider>().AsSingle().WithArguments(_roster);
            Container.BindInterfacesTo<DirectSpriteProvider>().AsSingle().WithArguments(_roster);
        }
    }
}