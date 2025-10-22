using Auto_Gladiators.Game.Scripts.Characters;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public struct SelectPlayerData
    {
        public string PlayerId { get; }
        public int? Character { get; }

        public SelectPlayerData(string playerId, int? character)
        {
            PlayerId = playerId;
            Character = character;
        }
    }
}