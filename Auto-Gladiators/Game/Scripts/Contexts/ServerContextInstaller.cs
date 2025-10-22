using Auto_Gladiators.Game.Scripts.Characters;
using Auto_Gladiators.Game.Scripts.DebugContainers;
using Auto_Gladiators.Game.Scripts.FakeConnections.Installers;
using Auto_Gladiators.Game.Scripts.Players;
using Auto_Gladiators.Game.Scripts.ProxyConnection;
using Auto_Gladiators.Game.Scripts.ServerMessengers;
using Modules.Contexts;

namespace Auto_Gladiators.Game.Scripts.Contexts
{
    public class ServerContextInstaller : InitializableContextInstaller
    {
        protected override void InstallContext()
        {
            ServerPlayerInstaller.Install(Container);
            ServerCharacterInstaller.Install(Container);
            ServerMessengerInstaller.Install(Container);
            ServerProxyConnectionInstaller.Install(Container);
            FakeConnectionInstaller.Install(Container);
            ServerContainerInstaller.Install(Container);
        }
    }
}