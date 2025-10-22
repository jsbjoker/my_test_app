using System.Threading;
using Cysharp.Threading.Tasks;

namespace Modules.UI
{
    public interface IUIPresenter
    {
        UniTask ShowAsync(CancellationToken token = default);
        UniTask ShowAsync<TModel>(TModel model, CancellationToken token = default);
        UniTask HideAsync(CancellationToken token = default);
    }
}