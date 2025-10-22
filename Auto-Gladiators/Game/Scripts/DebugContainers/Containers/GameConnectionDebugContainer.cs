using System.ComponentModel;
using Auto_Gladiators.Common.Scripts.DebugContainers;
using Auto_Gladiators.Common.Scripts.GameStateMachine;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Networking;
using SRDebugger;

namespace Auto_Gladiators.Game.Scripts.DebugContainers
{
    public sealed class GameConnectionDebugContainer : DebugContainerBase
    {
        private readonly IGameStateMachine _gameStateMachine;
        private readonly INetworkingFacade _networkingFacade;

        public GameConnectionDebugContainer(IGameStateMachine gameStateMachine, INetworkingFacade networkingFacade)
        {
            _gameStateMachine = gameStateMachine;
            _networkingFacade = networkingFacade;
        }
        
        [TabName("Options")]
        [Category("Connection")]
        [DisplayName(nameof(Disconnect))]
        [UsedImplicitly]
        public void Disconnect()
        {
            if (!_networkingFacade.ClientNetworking.IsConnected) return;
            _gameStateMachine.EnterStateAsync<ClientLoadingMetaState>().Forget();
        }
    }
}