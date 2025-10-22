using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;
using Zenject;

namespace Auto_Gladiators.Game.Scripts.Economies
{
    public class ClientEconomyInstaller : Installer<ClientEconomyInstaller>   
    {
        public override void InstallBindings()
        {
            Container.Bind<ISubFactory<IPlayer, PlayerDataMsg>>().To<ClientPlayerEconomyFactory>().AsSingle();
        }
    }
}