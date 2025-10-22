using Cysharp.Threading.Tasks;
using Modules.Entities;
using UniRx;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public interface IMatchStateEntity : IEntity
    {
        IReadOnlyReactiveProperty<EMatchState> State { get; }
        public UniTask SyncMatchState<T>(T message) where T : struct, IMatchStateMessage;
    }
}