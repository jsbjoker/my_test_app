using System.ComponentModel;
using Auto_Gladiators.Common.Scripts.DebugContainers;
using Auto_Gladiators.Common.Scripts.GameStateMachine;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Networking;
using SRDebugger;

namespace Auto_Gladiators.Meta.Scripts.DebugContainers
{
    public sealed class MetaConnectionDebugContainer : DebugContainerBase
    {
        private readonly IGameStateMachine _gameStateMachine;
        private readonly INetworkingFacade _networkingFacade;

        [TabName("Options")]
        [Category("Connection")]
        [DisplayName(nameof(Address))]
        public string Address { get; set; } = "localhost";
        
        [TabName("Options")]
        [Category("Connection")]
        [DisplayName(nameof(Port))]
        public string Port { get; set; } = "7777";
        
        [TabName("Options")]
        [Category("Connection")]
        [DisplayName(nameof(Connections))]
        public int Connections { get; set; } = 2;

        public MetaConnectionDebugContainer(IGameStateMachine gameStateMachine, INetworkingFacade networkingFacade)
        {
            _gameStateMachine = gameStateMachine;
            _networkingFacade = networkingFacade;
        }
        
        [TabName("Options")]
        [Category("Connection")]
        [DisplayName(nameof(Connect))]
        [UsedImplicitly]
        public void Connect()
        {
            _gameStateMachine.EnterStateAsync<ClientConnectingState, ClientConnectionInfo>(new ClientConnectionInfo(Address, Port)).Forget();
        }
        
        [TabName("Options")]
        [Category("Connection")]
        [DisplayName(nameof(StartHost))]
        [UsedImplicitly]
        public void StartHost()
        {
            _gameStateMachine.EnterStateAsync<HostStartState, ServerInitInfo>(new ServerInitInfo(Address, Port, EConnectionMode.Host, Connections)).Forget();
        }
        
        [TabName("Options")]
        [Category("Connection")]
        [DisplayName(nameof(StartServer))]
        [UsedImplicitly]
        public void StartServer()
        {
            _gameStateMachine.EnterStateAsync<ServerConnectingState, ServerInitInfo>(new ServerInitInfo(Address, Port, maxConnections: Connections)).Forget();
        }
        
        [TabName("Options")]
        [Category("Connection")]
        [DisplayName(nameof(Disconnect))]
        [UsedImplicitly]
        public void Disconnect()
        {
            if (!_networkingFacade.ClientNetworking.IsConnected)
            {
                _networkingFacade.ServerNetworking.StopServerAsync().Forget();
                return;
            }
            _networkingFacade.ClientNetworking.DisconnectAsync().Forget();
        }
    }
}