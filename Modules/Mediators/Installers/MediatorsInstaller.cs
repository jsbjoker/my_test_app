using Modules.Mediators.Disposables;
using Modules.Mediators.FixedUpdate;
using Modules.Mediators.Initialize;
using Modules.Mediators.Update;
using Zenject;

namespace Modules.Mediators
{
    public class MediatorsInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<DisposableMediator>().AsSingle();
            Container.BindInterfacesTo<FixedUpdateMediator>().AsSingle();
            Container.BindInterfacesTo<InitializeMediator>().AsSingle();
            Container.BindInterfacesTo<UpdateMediator>().AsSingle();
        }
    }
}