using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Contexts;
using Modules.Loggers;
using Modules.SceneManagement;
using Modules.StateMachine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public abstract class LoadingGameBaseState : DisposableState, IDisposable, IGameState
    {
        private readonly ISceneManager _sceneManager;
        protected readonly ILogger Logger;

        protected LoadingGameBaseState(ISceneManager sceneManager, ILogger logger)
        {
            _sceneManager = sceneManager;
            Logger = logger;
        }

        protected async UniTask LoadSceneAndContext(string sceneName, LoadSceneMode mode = LoadSceneMode.Single, CancellationToken token = default)
        {
            try
            {
                var container = await _sceneManager.LoadSceneAsync<DiContainer>(sceneName, mode, token);
                if (container == null)
                {
                    throw new ArgumentException($"Cannot get container after load scene, maybe need use zenject scene loader");
                }
                var context = container.Resolve<ContextInitializer>();
                await context.InitializeAsync(token);
                Logger.Log(GetType().Name, $"Initialize context for: {sceneName}");
            }
            catch (OperationCanceledException)
            {
                //ignored
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
            }
        }
    }
}