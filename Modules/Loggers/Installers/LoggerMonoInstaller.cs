using Zenject;

namespace Modules.Loggers
{
    public class LoggerMonoInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<DefaultLogger>().AsSingle();
        }
    }
}