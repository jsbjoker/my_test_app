using System;
using Auto_Gladiators.Game.Scripts.Characters;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    [Serializable]
    public struct PlayerSelectMsg : INetworkMessage
    {
        public int? Character;

        public PlayerSelectMsg(int? character)
        {
            Character = character;
        }
    }
}