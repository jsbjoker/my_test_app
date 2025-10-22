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
    public class ClientConnectingState : DisposableState, IDisposable, IGameState
    {
        private readonly IClientNetworking _clientNetworking;
        private readonly IAuth _auth;
        private readonly ILogger _logger;
        private readonly CompositeDisposable _disposable = new();
        
        private UniTaskCompletionSource _getAuthSource = new();

        public ClientConnectingState(IClientNetworking clientNetworking, IAuth auth, ILogger logger)
        {
            _clientNetworking = clientNetworking;
            _auth = auth;
            _logger = logger;
            _clientNetworking.OnHandleMessage<GetAuthMsg>().Subscribe(_ =>
            {
                _getAuthSource.TrySetResult();
            }).AddTo(_disposable);
        }

        public override async UniTask EnterAsync<T>(T data, CancellationToken token = default)
        {
            try
            {
                var clientConnectionInfo = GetData<T, ClientConnectionInfo>(data);
                await _clientNetworking.ConnectAsync(clientConnectionInfo, token);
                await _getAuthSource.Task;
                var serverAuthResult = await _clientNetworking.Connection.SendAsync<AuthMsg, AuthResultMsg>(new AuthMsg(_auth.PlayerId), token);
                if (!serverAuthResult.Result) throw new OperationCanceledException();
                StateMachine.EnterStateAsync<ClientLoadingGameState>().Forget();
            }
            catch (OperationCanceledException)
            {
                StateMachine.EnterStateAsync<ClientMetaState>().Forget();
            }
            catch (Exception e)
            {
                _logger.LogException(e);
                StateMachine.EnterStateAsync<ClientMetaState>().Forget();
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