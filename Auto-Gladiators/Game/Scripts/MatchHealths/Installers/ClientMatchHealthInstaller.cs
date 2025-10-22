using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;
using Zenject;

namespace Auto_Gladiators.Game.Scripts.MatchHealths
{
    public class ClientMatchHealthInstaller : Installer<ClientMatchHealthInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<ISubFactory<IPlayer, PlayerDataMsg>>().To<ClientMatchHealthFactory>().AsSingle();
        }
    }
}