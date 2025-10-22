using System;
using System.Threading;
using Auto_Gladiators.Common.Scripts.Helpers;
using Cysharp.Threading.Tasks;
using Modules.SceneManagement;
using Modules.StateMachine;
using UnityEngine.SceneManagement;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public class ClientLoadingMetaState : DisposableState, IDisposable, IGameState
    {
        private readonly ISceneManager _sceneManager;

        public ClientLoadingMetaState(ISceneManager sceneManager)
        {
            _sceneManager = sceneManager;
        }

        public override async UniTask EnterAsync(CancellationToken token = default)
        {
            await _sceneManager.LoadSceneAsync(ScenesNames.MetaScene, LoadSceneMode.Single, token);
            StateMachine.EnterStateAsync<ClientMetaState>(token).Forget();
        }
    }
}