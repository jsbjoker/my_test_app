using System;
using Zenject;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine.Installers
{
    public class GameStateMachineInstaller : Installer<GameStateMachineInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind(typeof(IInitializable), typeof(IGameStateMachine)).To<GameStateMachine>().AsSingle().NonLazy();

            Container.BindInterfacesTo<ParrelSyncArgsProvider>().AsSingle();

            //client
            Container.Bind(typeof(IDisposable), typeof(IGameState)).To<ClientAuthState>().AsSingle();
            Container.Bind(typeof(IDisposable), typeof(IGameState)).To<ClientConnectingState>().AsSingle();
            Container.Bind(typeof(IDisposable), typeof(IGameState)).To<ClientGameState>().AsSingle();
            Container.Bind(typeof(IDisposable), typeof(IGameState)).To<ClientInitState>().AsSingle();
            Container.Bind(typeof(IDisposable), typeof(IGameState)).To<ClientLoadingMetaState>().AsSingle();
            Container.Bind(typeof(IDisposable), typeof(IGameState)).To<ClientLoadingGameState>().AsSingle();
            Container.Bind(typeof(IDisposable), typeof(IGameState)).To<ClientMetaState>().AsSingle();
            
            //host
            Container.Bind(typeof(IDisposable), typeof(IGameState)).To<HostConnectingState>().AsSingle();
            Container.Bind(typeof(IDisposable), typeof(IGameState)).To<HostGameState>().AsSingle();
            Container.Bind(typeof(IDisposable), typeof(IGameState)).To<HostLoadingGameState>().AsSingle();
            Container.Bind(typeof(IDisposable), typeof(IGameState)).To<HostStartState>().AsSingle();
        }
    }
}