using Cysharp.Threading.Tasks;

namespace Modules.UI
{
    public interface IUIPresenterFactory
    {
        UniTask<TPresenter> CreatePresenterAsync<TPresenter>(params object[] args) where TPresenter : IUIPresenter;
        UniTask<TPresenter> CreateWindowPresenterAsync<TPresenter>()where TPresenter : IUIWindowPresenter;
    }
}