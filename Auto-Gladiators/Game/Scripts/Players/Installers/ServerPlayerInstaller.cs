using Zenject;

namespace Auto_Gladiators.Game.Scripts.Players
{
    public class ServerPlayerInstaller : Installer<ServerPlayerInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<Modules.Factories.IFactory<IPlayer, PlayerServerCreationContext>>().To<ServerPlayerFactory>().AsSingle();
            Container.Bind<IServerPlayerStorage>().To<ServerPlayerStorage>().AsSingle();
            Container.BindInterfacesTo<ServerPlayerInitializer>().AsSingle();
        }
    }
}