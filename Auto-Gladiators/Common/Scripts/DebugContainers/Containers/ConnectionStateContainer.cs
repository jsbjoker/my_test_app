using System.ComponentModel;
using Modules.Networking;
using SRDebugger;

namespace Auto_Gladiators.Common.Scripts.DebugContainers
{
    public class ConnectionStateContainer : DebugContainerBase
    {
        private readonly INetworkingFacade _networkingFacade;

        [TabName("Options")]
        [Sort(0)]
        [Category("ConnectionState")]
        [DisplayName("IsConnected")]
        public bool ConnectionState => _networkingFacade.ClientNetworking.IsConnected || _networkingFacade.ServerNetworking.IsActive;
        
        [TabName("Options")]
        [Sort(1)]
        [Category("ConnectionState")]
        [DisplayName("Connection mode")]
        public string ConnectionMode => GetMode();

        public ConnectionStateContainer(INetworkingFacade networkingFacade)
        {
            _networkingFacade = networkingFacade;
        }

        private string GetMode()
        {
            if (!_networkingFacade.ClientNetworking.IsConnected && !_networkingFacade.ServerNetworking.IsActive) return "None";
            return _networkingFacade.ServerNetworking.IsActive
                ? _networkingFacade.ServerNetworking.ConnectionMode.ToString()
                : _networkingFacade.ClientNetworking.ConnectionMode.ToString();
        }
    }
}