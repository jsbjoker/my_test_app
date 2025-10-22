using System;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    [Serializable]
    public struct MatchStateMsg : IMatchStateMessage
    {
        public EMatchState State;

        EMatchState IMatchStateMessage.State => State;

        public MatchStateMsg(EMatchState state)
        {
            State = state;
        }
    }
}