using Zenject;

namespace Auto_Gladiators.Common.Scripts.MessageRegistrars
{
    public class MessageRegistratorInstaller : Installer<MessageRegistratorInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<ClientMessageRegistrator>().AsSingle();
            Container.BindInterfacesTo<ServerMessageRegistrator>().AsSingle();
        }
    }
}