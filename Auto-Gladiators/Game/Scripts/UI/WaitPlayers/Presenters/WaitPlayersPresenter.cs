using System.Threading;
using Auto_Gladiators.Game.Scripts.MatchStateMachines;
using Cysharp.Threading.Tasks;
using Modules.AssetProviders;
using Modules.Networking;
using Modules.UI;
using UniRx;

namespace Auto_Gladiators.Game.Scripts.UI.WaitPlayers
{
    [PresenterWindowSettings(EAssetKey.UI_WaitPlayersView, ERoot.Hud)]
    public sealed class WaitPlayersPresenter : UIPresenter<WaitPlayersView>, IUIWindowPresenter
    {
        private readonly IClientNetworking _clientNetworking;
        private CompositeDisposable _disposable;
        
        public WaitPlayersPresenter(IClientNetworking clientNetworking)
        {
            _clientNetworking = clientNetworking;
        }

        public override async UniTask ShowAsync(CancellationToken token = default)
        {
            _disposable = new();
            _clientNetworking.OnHandleMessage<PlayersWaitsMsg>().Subscribe(HandlePlayersChange).AddTo(_disposable);
            await View.ShowAsync(token);
        }

        private void HandlePlayersChange(PlayersWaitsMsg msg)
        {
            View.SetReadyConnected($"Players ready: {msg.Current}/{msg.Target}");
        }

        public override async UniTask HideAsync(CancellationToken token = default)
        {
            _disposable?.Dispose();
            await View.HideAsync(token);
        }
    }
}