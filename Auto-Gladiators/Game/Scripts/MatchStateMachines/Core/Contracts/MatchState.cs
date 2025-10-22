using Modules.Mediators.Disposables;
using Modules.StateMachine;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public abstract class MatchState : DisposableState, IMatchState, IDisposeListener
    {
        public abstract EMatchState State { get; }
    }
}