using AYellowpaper.SerializedCollections;
using UnityEngine;
using Zenject;

namespace Modules.UI
{
    public class UIInstaller : MonoInstaller
    {
        [SerializeField] private SerializedDictionary<ERoot, Transform> _roots;
         
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<UIRootProvider>().AsSingle().WithArguments(_roots);
            Container.BindInterfacesTo<UIManager>().AsSingle();
            Container.BindInterfacesTo<UIPresenterFactory>().AsSingle();
        }
    }
}