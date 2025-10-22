using System.Threading;
using Auto_Gladiators.Game.Scripts.UI.WaitPlayers;
using Cysharp.Threading.Tasks;
using Modules.Networking;
using Modules.UI;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public class ClientWaitPlayersState : ClientMatchState
    {
        private readonly IUIManager _uiManager;

        public override EMatchState State => EMatchState.WaitPlayers;

        public ClientWaitPlayersState(IClientNetworking clientNetworking, IUIManager uiManager) : base(clientNetworking)
        {
            _uiManager = uiManager;
        }

        public override async UniTask EnterAsync(CancellationToken token = default)
        {
            await _uiManager.ShowAsync<WaitPlayersPresenter>(token);
            SendStateReadyAsync(token).Forget();
        }

        public override async UniTask ExitAsync(CancellationToken token = default)
        {
            await _uiManager.HideAsync<WaitPlayersPresenter>(token);
        }
    }
}