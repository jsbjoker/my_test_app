using Zenject;

namespace Modules.Loggers
{
    public class LoggerInstaller : Installer<LoggerInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<DefaultLogger>().AsSingle();
        }
    }
}