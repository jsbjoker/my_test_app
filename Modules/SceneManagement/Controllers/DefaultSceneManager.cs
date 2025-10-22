using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Loggers;
using UniRx;
using UnityEngine.SceneManagement;

namespace Modules.SceneManagement
{
    public class DefaultSceneManager : ISceneManager
    {
        private readonly ILogger _logger;
        private readonly Subject<(string scene, LoadSceneMode mode)> _loadSceneSubject = new();
        private readonly Subject<string> _unLoadSceneSubject = new();

        public IObservable<(string scene, LoadSceneMode mode)> OnSceneLoaded => _loadSceneSubject;
        public IObservable<string> OnSceneUnLoaded => _unLoadSceneSubject;

        public DefaultSceneManager(ILogger logger)
        {
            _logger = logger;
        }
        
        public async UniTask LoadSceneAsync(string sceneName, LoadSceneMode mode, CancellationToken token = default)
        {
            await LoadSceneAsync<Unit>(sceneName, mode, token);
        }

        public async UniTask<T> LoadSceneAsync<T>(string sceneName, LoadSceneMode mode, CancellationToken token = default)
        {
            try
            {
                await SceneManager.LoadSceneAsync(sceneName, mode).WithCancellation(token);
                _loadSceneSubject?.OnNext((sceneName, mode));
            }
            catch (ArgumentNullException)
            {
                //
            }
            catch (OperationCanceledException)
            {
                //
            }
            catch (Exception e)
            {
                _logger.LogException(e);
            }
            return default;
        }

        public async UniTask UnLoadSceneAsync(string sceneName, LoadSceneMode mode, CancellationToken token = default)
        {
            try
            {
                await SceneManager.UnloadSceneAsync(sceneName).WithCancellation(token);
                _unLoadSceneSubject.OnNext(sceneName);
            }
            catch (ArgumentNullException)
            {
                //
            }
            catch (OperationCanceledException)
            {
                //
            }
            catch (Exception e)
            {
                _logger.LogException(e);
            }
        }

        public void SetActiveScene(string sceneName)
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(sceneName));
        }
    }
}