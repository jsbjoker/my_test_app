using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;
using Modules.Mediators.Disposables;
using UnityEngine;
using Zenject;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public class ServerMatchGsmInstaller : MonoInstaller
    {
        [SerializeField] private MatchSettings _matchSettings;
        
        public override void InstallBindings()
        {
            Container.BindInstance(_matchSettings).AsSingle();
            
            Container.BindInterfacesAndSelfTo<ServerMatchStateMachine>().AsSingle();
            Container.Bind<ISubFactory<IPlayer, PlayerServerCreationContext>>().To<MatchEntityFactory>().AsSingle();
            
            Container.Bind(typeof(IMatchState), typeof(IDisposeListener)).To<ServerWaitPlayersState>().AsSingle();
            Container.Bind(typeof(IMatchState), typeof(IDisposeListener)).To<ServerSelectCharacterState>().AsSingle();
            Container.Bind(typeof(IMatchState), typeof(IDisposeListener)).To<ServerInitMatchState>().AsSingle();
        }
    }
}