using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Mediators.Disposables;
using Modules.Networking;
using UniRx;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public class ClientMatchStateMachine : MatchStateMachine, IDisposeListener
    {
        private readonly CompositeDisposable _compositeDisposable = new();

        public ClientMatchStateMachine(List<IMatchState> states, IClientNetworking clientNetworking) : base(states)
        {
            clientNetworking.OnHandleMessage<IMatchStateMessage>().Subscribe(HandleStateChange).AddTo(_compositeDisposable);
        }

        private void HandleStateChange(IMatchStateMessage msg)
        {
            _ = msg.State switch
            {
                EMatchState.WaitPlayers => EnterStateAsync<ClientWaitPlayersState>(),
                EMatchState.SelectCharacter => EnterStateAsync<ClientSelectCharacterState, IMatchStateMessage>(msg),
                EMatchState.BeforeStartInit => EnterStateAsync<ClientInitMatchState, IMatchStateMessage>(msg),
                _ => throw new NotImplementedException("Cannot find state: " + msg.State)
            };
        }

        public override UniTask InitializeAsync(CancellationToken token = default)
        {
            return UniTask.CompletedTask;
        }

        public void Dispose()
        {
            _compositeDisposable?.Dispose();
        }
    }
}