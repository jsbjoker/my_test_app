using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Modules.AssetProviders
{
    public class DirectPrefabProvider<T> : IPrefabProvider<T> where T : Component
    {
        private readonly T _instance;
        private readonly List<T> _created = new();

        public T First => _created.Count > 0 ? _created[0] : null;
        
        public IReadOnlyList<T> CreatedObjects => _created;

        public DirectPrefabProvider(T instance)
        {
            _instance = instance;
        }

        public UniTask LoadAsync(CancellationToken token = default) => UniTask.CompletedTask;

        public UniTask<T> InstantiateAsync(Transform parent, CancellationToken token = default)
        {
            var created = Object.Instantiate(_instance, parent);
            _created.Add(created);
            return UniTask.FromResult(created);
        }

        public void Release() {}
    }
}