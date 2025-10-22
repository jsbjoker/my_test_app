using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace Modules.SceneManagement
{
    public interface ISceneManager
    {
        IObservable<(string scene, LoadSceneMode mode)> OnSceneLoaded { get; }
        IObservable<string> OnSceneUnLoaded { get; }
        UniTask LoadSceneAsync(string sceneName, LoadSceneMode mode, CancellationToken token = default);
        UniTask UnLoadSceneAsync(string sceneName, LoadSceneMode mode, CancellationToken token = default);
        UniTask<T> LoadSceneAsync<T>(string sceneName, LoadSceneMode mode, CancellationToken token = default);
        void SetActiveScene(string sceneName);
    }
}