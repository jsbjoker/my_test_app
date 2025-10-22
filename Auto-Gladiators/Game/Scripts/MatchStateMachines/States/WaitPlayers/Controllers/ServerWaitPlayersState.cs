using System;
using System.Threading;
using Auto_Gladiators.Game.Scripts.Players;
using Auto_Gladiators.Game.Scripts.ServerMessengers;
using Cysharp.Threading.Tasks;
using UniRx;
using ILogger = Modules.Loggers.ILogger;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public class ServerWaitPlayersState : ServerMatchState
    {
        private readonly IServerMessenger _messenger;
        private readonly ILogger _logger;

        public override EMatchState State => EMatchState.WaitPlayers;

        public ServerWaitPlayersState(IServerPlayerStorage serverPlayersStorage, IServerMessenger messenger,
            ILogger logger) : base(serverPlayersStorage)
        {
            _messenger = messenger;
            _logger = logger;
        }

        public override UniTask EnterAsync(CancellationToken token = default)
        {
            StateDisposable = new CompositeDisposable();

            OnAdd.Subscribe(HandlePlayerConnected).AddTo(StateDisposable);
            
            WaitAllPlayers(token).Forget();
            
            return UniTask.CompletedTask;
        }

        private async void HandlePlayerConnected(DictionaryAddEvent<string, IPlayer> added)
        {
            try
            {
                await Sync(added.Value, new MatchStateMsg(State));
                _messenger.SendAllAsync(new PlayersWaitsMsg(PlayersStorage.Items.Count, 2)).Forget();
            }
            catch (OperationCanceledException)
            {
                //ignored
            }
            catch (Exception e)
            {
                _logger.LogException(e);
            }
        }

        private async UniTask WaitAllPlayers(CancellationToken token = default)
        {
            await UniTask.WaitUntil(() => PlayersStorage.Items.Count == 2 && AllReady, cancellationToken: token);
            StateMachine.EnterStateAsync<ServerSelectCharacterState>().Forget();
        }
    }
}