using System;
using System.Threading;
using Auto_Gladiators.Common.Scripts.Messages;
using Cysharp.Threading.Tasks;
using Modules.Networking;
using Modules.StateMachine;
using UniRx;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public class ClientGameState : DisposableState, IDisposable, IGameState
    {
        private readonly IClientNetworking _clientNetworking;

        public ClientGameState(IClientNetworking clientNetworking)
        {
            _clientNetworking = clientNetworking;
        }

        public override UniTask EnterAsync(CancellationToken token = default)
        {
            StateDisposable = new();
            _clientNetworking.OnDisconnect.Subscribe(HandleClientDisconnect).AddTo(StateDisposable);
            _clientNetworking.Connection.SendAsync<ClientReadyMsg>(default, token);
            return UniTask.CompletedTask;
        }

        private void HandleClientDisconnect(Unit _)
        {
            StateMachine.EnterStateAsync<ClientLoadingMetaState>().Forget();
        }
    }
}