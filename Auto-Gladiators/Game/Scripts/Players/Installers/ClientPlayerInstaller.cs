using Zenject;

namespace Auto_Gladiators.Game.Scripts.Players
{
    public class ClientPlayerInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<Modules.Factories.IFactory<IPlayer, PlayerDataMsg>>().To<ClientPlayerFactory>().AsSingle();
            Container.Bind<IClientPlayerStorage>().To<ClientPlayerStorage>().AsSingle();
        }
    }
}