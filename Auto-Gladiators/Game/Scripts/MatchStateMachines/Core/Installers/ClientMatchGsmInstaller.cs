using Modules.Mediators.Disposables;
using Zenject;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public class ClientMatchGsmInstaller : Installer<ClientMatchGsmInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<ClientMatchStateMachine>().AsSingle();
            
            Container.Bind(typeof(IMatchState), typeof(IDisposeListener)).To<ClientWaitPlayersState>().AsSingle();
            Container.Bind(typeof(IMatchState), typeof(IDisposeListener)).To<ClientSelectCharacterState>().AsSingle();
            Container.Bind(typeof(IMatchState), typeof(IDisposeListener)).To<ClientInitMatchState>().AsSingle();
        }
    }
}