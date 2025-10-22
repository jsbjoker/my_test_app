using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Contexts;
using UnityEngine;

namespace Modules.AssetProviders
{
    public class DirectAssetProvider : IAssetProvider, IContextInitializable
    {
        private readonly DirectAssetRoster _roster;
        private readonly Dictionary<Type, List<IProvider>> _storages = new();

        public DirectAssetProvider(DirectAssetRoster roster)
        {
            _roster = roster;
        }

        public UniTask InitializeAsync(CancellationToken token = default) => UniTask.CompletedTask;

        public UniTask<IPrefabProvider<T>> GetPrefabProviderAsync<T>(EAssetKey key) where T : Component
        {
            if (_roster.Assets.ContainsKey(key))
            {
                var provider = new DirectPrefabProvider<T>(_roster.Assets[key].Value.GetComponent<T>());
                _storages.TryAdd(typeof(T), new List<IProvider>());
                _storages[typeof(T)].Add(provider);
                return UniTask.FromResult<IPrefabProvider<T>>(provider);
            }
            throw new KeyNotFoundException($"Cannot find asset with key: {key.ToString()}");
        }

        public UniTask ReleaseAssetAsync(EAssetKey key) => UniTask.CompletedTask;
    }
}