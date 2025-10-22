using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;
using UnityEngine;
using Zenject;

namespace Auto_Gladiators.Game.Scripts.Economies
{
    public class ServerEconomyInstaller : MonoInstaller
    {
        [SerializeField] private EconomySettings _economySettings;

        public override void InstallBindings()
        {
            Container.BindInstance(_economySettings);
            
            Container.Bind<ISubFactory<IPlayer, PlayerServerCreationContext>>().To<ServerPlayerEconomyFactory>().AsSingle();
        }
    }
}