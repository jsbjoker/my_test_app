using Zenject;

namespace Auto_Gladiators.Game.Scripts.ServerMessengers
{
    public class ServerMessengerInstaller : Installer<ServerMessengerInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<ServerMessenger>().AsSingle();
        }
    }
}