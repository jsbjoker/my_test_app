using Cysharp.Threading.Tasks;
using Modules.Networking;
using UniRx;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public class MatchStateEntity : IMatchStateEntity
    {
        private readonly ReactiveProperty<EMatchState> _state = new(EMatchState.None);
        
        private readonly IServerConnection _connection;
        public IReadOnlyReactiveProperty<EMatchState> State => _state;

        public MatchStateEntity(IServerConnection connection)
        {
            _connection = connection;
        }
        
        public async UniTask SyncMatchState<T>(T message) where T : struct, IMatchStateMessage
        {
            var result = await _connection.SendAsync<T, MatchStateMsg>(message);
            _state.Value = result.State;
        }
    }
}