using System;
using System.Threading;
using Auto_Gladiators.Common.Scripts.Messages;
using Cysharp.Threading.Tasks;
using Modules.Networking;
using Modules.StateMachine;
using UniRx;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public class HostGameState : DisposableState, IDisposable, IGameState
    {
        private readonly INetworkingFacade _networkingFacade;

        public HostGameState(INetworkingFacade networkingFacade)
        {
            _networkingFacade = networkingFacade;
        }

        public override UniTask EnterAsync(CancellationToken token = default)
        {
            StateDisposable = new();
            _networkingFacade.ServerNetworking.OnStop.Amb(_networkingFacade.ClientNetworking.OnDisconnect).First().Subscribe(HandleClientDisconnect).AddTo(StateDisposable);
            _networkingFacade.ClientNetworking.Connection.SendAsync<ClientReadyMsg>(default, token).Forget();
            return UniTask.CompletedTask;
        }

        private void HandleClientDisconnect(Unit _)
        {
            StateMachine.EnterStateAsync<ClientLoadingMetaState>().Forget();
        }
    }
}