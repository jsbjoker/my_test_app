using System;
using System.Collections.Generic;
using Auto_Gladiators.Game.Scripts.Stats;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.Characters
{
    [Serializable]
    public struct CharacterDataMsg : INetworkMessage
    {
        public int? CharacterType;
        public List<StatData> Stats;
    }
}