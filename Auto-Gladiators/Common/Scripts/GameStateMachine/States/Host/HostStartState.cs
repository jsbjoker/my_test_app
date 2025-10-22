using System;
using System.Threading;
using Auto_Gladiators.Common.Scripts.Authentications.Messages;
using Auto_Gladiators.Common.Scripts.Helpers;
using Cysharp.Threading.Tasks;
using Modules.Loggers;
using Modules.Networking;
using Modules.SceneManagement;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public class HostStartState : LoadingGameBaseState
    {
        private readonly INetworkingFacade _networkFacade;

        public HostStartState(INetworkingFacade networkFacade, ISceneManager sceneManager,
            ILogger logger) : base(sceneManager, logger)
        {
            _networkFacade = networkFacade;
        }

        public override async UniTask EnterAsync<T>(T data, CancellationToken token = default)
        {
            try
            {
                var serverInitInfo = GetData<T, ServerInitInfo>(data);
                await LoadSceneAndContext(ScenesNames.Server, token: token);
                await _networkFacade.ServerNetworking.StartServerAsync(serverInitInfo, token);
                StateMachine.EnterStateAsync<HostConnectingState>().Forget();
            }
            catch (OperationCanceledException)
            {
                StateMachine.EnterStateAsync<ClientLoadingMetaState>().Forget();
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                StateMachine.EnterStateAsync<ClientLoadingMetaState>().Forget();
            }
        }
    }
}