using System;
using Modules.Networking;

namespace Auto_Gladiators.Common.Scripts.Messages
{
    [Serializable]
    public struct ServerReadyMsg : INetworkMessage {}
    
    [Serializable]
    public struct ClientReadyMsg : INetworkMessage{}
}