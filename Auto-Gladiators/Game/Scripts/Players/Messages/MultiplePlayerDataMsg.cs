using System;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.Players
{
    [Serializable]
    public struct MultiplePlayerDataMsg : INetworkMessage
    {
        public PlayerDataMsg[] PlayersInfo;
    }
}