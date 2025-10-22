using System;
using System.Threading;
using Auto_Gladiators.Common.Scripts.Authentications;
using Auto_Gladiators.Common.Scripts.Authentications.Messages;
using Cysharp.Threading.Tasks;
using Modules.Loggers;
using Modules.Networking;
using Modules.StateMachine;
using UniRx;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public class HostConnectingState : DisposableState, IDisposable, IGameState
    {
        private readonly IClientNetworking _clientNetworking;
        private readonly IAuth _auth;
        private readonly ILogger _logger;
        private readonly CompositeDisposable _disposable = new();

        private UniTaskCompletionSource _getAuthSource = new();

        public HostConnectingState(IClientNetworking clientNetworking, IAuth auth, ILogger logger)
        {
            _clientNetworking = clientNetworking;
            _auth = auth;
            _logger = logger;
            _clientNetworking.OnHandleMessage<GetAuthMsg>().Subscribe(_ =>
            {
                _getAuthSource.TrySetResult();
            }).AddTo(_disposable);
        }
        
        public override async UniTask EnterAsync(CancellationToken token = default)
        {
            try
            {
                await _getAuthSource.Task;
                var result = await _clientNetworking.Connection.SendAsync<AuthMsg, AuthResultMsg>(new AuthMsg(_auth.PlayerId), token);
                if (!result.Result) throw new OperationCanceledException();
                StateMachine.EnterStateAsync<HostLoadingGameState>().Forget();
            }
            catch (OperationCanceledException)
            {
                StateMachine.EnterStateAsync<ClientLoadingMetaState>().Forget();
            }
            catch (Exception e)
            {
                _logger.LogException(e);
                StateMachine.EnterStateAsync<ClientLoadingMetaState>().Forget();
            }
        }

        public override UniTask ExitAsync(CancellationToken token = default)
        {
            _getAuthSource = new UniTaskCompletionSource();
            return UniTask.CompletedTask;
        }

        public override void Dispose()
        {
            base.Dispose();
            _disposable?.Dispose();
        }
    }
}