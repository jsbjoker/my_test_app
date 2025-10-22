using System;
using Auto_Gladiators.Game.Scripts.Characters;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.Players
{
    [Serializable]
    public struct PlayerDataMsg : INetworkMessage
    {
        public string PlayerId;
        public int? MatchHealth;
        public int? PlayerEconomy;
        public CharacterDataMsg CharacterData;
    }
}