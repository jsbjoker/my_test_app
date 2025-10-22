using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.AssetProviders;
using Modules.Entities;
using UnityEngine;

namespace Modules.UI
{
    public abstract class UIPresenter<TView> : UIPresenterInitializable, IUIPresenter, IEntityContainer<IUIView> where TView : UIView
    {
        protected readonly List<IUIPresenter> SubPresenters = new();
        protected IPrefabProvider<TView> ViewProvider { get; private set; }

        protected TView View => ViewProvider.First;

        internal sealed override async UniTask LoadView(IAssetProvider assetProvider, Transform parent, EAssetKey key)
        {
            ViewProvider = await assetProvider.GetPrefabProviderAsync<TView>(key);
            await ViewProvider.InstantiateAsync(parent);
        }

        public virtual UniTask ShowAsync(CancellationToken token = default) => throw new NotImplementedException();
        public virtual UniTask ShowAsync<TModel>(TModel model, CancellationToken token = default) => throw new NotImplementedException();
        public virtual UniTask HideAsync(CancellationToken token = default) => throw new NotImplementedException();
        
        protected TResult GetData<TData, TResult>(TData data)
        {
            if (data is TResult result)
            {
                return result;
            }
            throw new ArgumentException($"State: {GetType().Name} required data: {typeof(TResult).Name}, but receive: {data.GetType().Name}");
        }

        public bool TryGetEntity<TComponent>(out TComponent component) where TComponent : IUIView
        {
            if (View.TryGetEntity(out TComponent target))
            {
                component = target;
                return true;
            }
            component = default;
            return false;
        }
        public TComponent GetEntity<TComponent>() where TComponent : IUIView => View.GetEntity<TComponent>();
        public void AddEntity<TComponent>(TComponent entity) where TComponent : IUIView => View.AddEntity(entity);

        public void ReplaceEntity<TComponent>(TComponent entity) where TComponent : IUIView => View.ReplaceEntity(entity);
        public void RemoveEntity<TComponent>() where TComponent : IUIView => View.RemoveEntity<TComponent>();
    }
}