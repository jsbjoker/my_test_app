using Modules.Networking;

namespace Auto_Gladiators.Common.Scripts.Networking
{
    public class NetworkingFacade : INetworkingFacade
    {
        public IClientNetworking ClientNetworking { get; }
        public IServerNetworking ServerNetworking { get; }
        
        
        public NetworkingFacade(IServerNetworking serverNetworking, IClientNetworking clientNetworking)
        {
            ServerNetworking = serverNetworking;
            ClientNetworking = clientNetworking;

        }
    }
}