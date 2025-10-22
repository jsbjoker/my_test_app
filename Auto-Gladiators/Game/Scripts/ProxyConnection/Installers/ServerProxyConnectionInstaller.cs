using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;
using Zenject;

namespace Auto_Gladiators.Game.Scripts.ProxyConnection
{
    public class ServerProxyConnectionInstaller : Installer<ServerProxyConnectionInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<ISubFactory<IPlayer, PlayerServerCreationContext>>().To<ServerProxyConnectionFactory>().AsSingle();
        }
    }
}