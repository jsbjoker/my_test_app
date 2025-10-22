using System;
using Modules.Networking;

namespace Auto_Gladiators.Common.Scripts.Authentications.Messages
{
    [Serializable]
    public struct AuthResultMsg : INetworkMessage
    {
        public bool Result;

        public AuthResultMsg(bool result)
        {
            Result = result;
        }
    }
}