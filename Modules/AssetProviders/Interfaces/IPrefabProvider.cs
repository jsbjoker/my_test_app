using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Modules.AssetProviders
{
    public interface IPrefabProvider<T> : IProvider where T : Component
    {
        T First { get; }
        IReadOnlyList<T> CreatedObjects { get; }
        UniTask LoadAsync(CancellationToken token = default);
        UniTask<T> InstantiateAsync(Transform parent, CancellationToken token = default);
        void Release();
    }
}