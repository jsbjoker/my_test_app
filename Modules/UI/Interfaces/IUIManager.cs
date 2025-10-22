using System.Threading;
using Cysharp.Threading.Tasks;

namespace Modules.UI
{
    public interface IUIManager
    {
        T Get<T>() where T : IUIWindowPresenter;
        UniTask<T> ShowAsync<T>(CancellationToken token = default) where T : IUIWindowPresenter;
        UniTask<T> ShowAsync<T, TModel>(TModel model, CancellationToken token = default) where T : IUIWindowPresenter;
        UniTask HideAsync<T>(CancellationToken token = default) where T : IUIWindowPresenter;
    }
}