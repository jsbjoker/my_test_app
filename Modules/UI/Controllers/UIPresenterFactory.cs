using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Modules.AssetProviders;
using Zenject;

namespace Modules.UI
{
    public class UIPresenterFactory : IUIPresenterFactory
    {
        private readonly DiContainer _container;
        private readonly IRootProvider _rootProvider;
        private readonly IAssetProvider _assetProvider;

        public UIPresenterFactory(DiContainer container, IRootProvider rootProvider, IAssetProvider assetProvider)
        {
            _container = container;
            _rootProvider = rootProvider;
            _assetProvider = assetProvider;
        }

        public UniTask<TPresenter> CreatePresenterAsync<TPresenter>(params object[] args) where TPresenter : IUIPresenter
        {
            return UniTask.FromResult(_container.Instantiate<TPresenter>(args));
        }

        public async UniTask<TPresenter> CreateWindowPresenterAsync<TPresenter>() where TPresenter : IUIWindowPresenter
        {
            if (typeof(TPresenter).GetCustomAttributes(typeof(PresenterWindowSettingsAttribute),false).FirstOrDefault() is not PresenterWindowSettingsAttribute settings)
            {
                throw new ArgumentOutOfRangeException($"Presenter {typeof(TPresenter).Name} doesnt have [PresenterRequireViewAttribute]");
            }

            var presenter = _container.Instantiate<TPresenter>();
            if (presenter is UIPresenterInitializable initializable)
            {
                await initializable.LoadView(_assetProvider, _rootProvider.GetRoot(settings.Root), settings.AssetKey);
            }
            return presenter;
        }
    }
}