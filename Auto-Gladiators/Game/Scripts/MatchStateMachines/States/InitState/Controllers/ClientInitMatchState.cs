using System.Threading;
using Auto_Gladiators.Game.Scripts.Players;
using Cysharp.Threading.Tasks;
using Modules.Extensions;
using Modules.Factories;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public class ClientInitMatchState : ClientMatchState
    {
        private readonly IFactory<IPlayer, PlayerDataMsg> _playerFactory;
        public override EMatchState State => EMatchState.BeforeStartInit;
        
        public ClientInitMatchState(IClientNetworking clientNetworking, IFactory<IPlayer, PlayerDataMsg> playerFactory) 
            : base(clientNetworking)
        {
            _playerFactory = playerFactory;
        }

        public override UniTask EnterAsync<T>(T data, CancellationToken token = default)
        {
            var players = GetData<T, InitStateMsg>(data);
            players.Players.PlayersInfo.ForEach(x => _playerFactory.Create(x));
            SendStateReadyAsync().Forget();
            return UniTask.CompletedTask;
        }
    }
}