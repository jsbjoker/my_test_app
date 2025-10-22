using System;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.Characters
{
    [Serializable]
    public struct MultipleCharacterDataMsg : INetworkMessage
    {
        public CharacterDataMsg[] CharacterInfo;
    }
}