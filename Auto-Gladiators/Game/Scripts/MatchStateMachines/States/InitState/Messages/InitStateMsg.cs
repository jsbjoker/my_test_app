using System;
using Auto_Gladiators.Game.Scripts.Players;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    [Serializable]
    public struct InitStateMsg : IMatchStateMessage
    {
        public EMatchState State;
        public MultiplePlayerDataMsg Players;
        EMatchState IMatchStateMessage.State => State;
    }
}