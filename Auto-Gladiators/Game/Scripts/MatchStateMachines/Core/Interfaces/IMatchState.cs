using Modules.StateMachine;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public interface IMatchState : IState
    {
        EMatchState State { get; }
    }
}