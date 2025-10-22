using System;
using Modules.Networking;

namespace Auto_Gladiators.Common.Scripts.Authentications.Messages
{
    [Serializable]
    public struct AuthMsg : INetworkMessage
    {
        public string PlayerId;

        public AuthMsg(string playerId)
        {
            PlayerId = playerId;
        }
    }
}