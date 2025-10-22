using System;
using System.Threading;
using Auto_Gladiators.Common.Scripts.Helpers;
using Cysharp.Threading.Tasks;
using Modules.SceneManagement;
using UnityEngine.SceneManagement;
using ILogger = Modules.Loggers.ILogger;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public class ClientLoadingGameState : LoadingGameBaseState
    {
        public ClientLoadingGameState(ISceneManager sceneManager, ILogger logger) : base(sceneManager, logger)
        {
            
        }

        public override async UniTask EnterAsync(CancellationToken token = default)
        {
            try
            {
                await LoadSceneAndContext(ScenesNames.GameScene, LoadSceneMode.Single, token);
                StateMachine.EnterStateAsync<ClientGameState>().Forget();
            }
            catch (OperationCanceledException)
            {
                StateMachine.EnterStateAsync<ClientLoadingMetaState>().Forget();
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
            }
        }
    }
}