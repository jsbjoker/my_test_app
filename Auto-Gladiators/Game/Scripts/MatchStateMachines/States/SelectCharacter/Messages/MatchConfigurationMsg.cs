using System;
using Auto_Gladiators.Game.Scripts.Characters;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    [Serializable]
    public struct MatchConfigurationMsg : IMatchStateMessage
    {
        public ECharacter[] MatchCharacters;
        public DateTime EndSelect;
        public EMatchState State;

        EMatchState IMatchStateMessage.State => State;

        public MatchConfigurationMsg(ECharacter[] matchCharacters, DateTime endSelect, EMatchState state)
        {
            MatchCharacters = matchCharacters;
            EndSelect = endSelect;
            State = state;
        }
    }
}