using System.Threading;
using Auto_Gladiators.Game.Scripts.Characters;
using Auto_Gladiators.Game.Scripts.UI.SelectCharacter;
using Cysharp.Threading.Tasks;
using Modules.Extensions;
using Modules.Networking;
using Modules.UI;
using UniRx;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public class ClientSelectCharacterState : ClientMatchState
    {
        private readonly IUIManager _uiManager;
        private readonly IClientNetworking _networking;
        public override EMatchState State => EMatchState.SelectCharacter;
        
        public ClientSelectCharacterState(IClientNetworking clientNetworking, IUIManager uiManager, IClientNetworking networking) : base(clientNetworking)
        {
            _uiManager = uiManager;
            _networking = networking;
        }

        public override async UniTask EnterAsync<T>(T message, CancellationToken token = default)
        {
            var configurationMsg = GetData<T, MatchConfigurationMsg>(message);
            StateDisposable = new CompositeDisposable();
            await _uiManager.ShowAsync<SelectCharacterPresenter, MatchConfigurationMsg>(configurationMsg, token);
            _networking.OnHandleMessage<GetSelectsMsg>().Subscribe(HandleGetCharacterMessage).AddTo(StateDisposable);
            SendStateReadyAsync(token).Forget();
        }

        private void HandleGetCharacterMessage(GetSelectsMsg msg)
        {
            var presenter = _uiManager.Get<SelectCharacterPresenter>();
            int? character = presenter.SelectedCharacter == ECharacter.None
                ? null
                : (int) presenter.SelectedCharacter;
            _networking.Connection.SendAsync(new PlayerSelectMsg(character));
        }
    }
}