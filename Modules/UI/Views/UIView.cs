using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Entities;

namespace Modules.UI
{
    public abstract class UIView : SerializedEntityContainer<IUIView>, IUIView
    {
        public virtual UniTask ShowAsync(CancellationToken token = default)
        {
            gameObject.SetActive(true);
            return UniTask.CompletedTask;
        }
        
        public virtual UniTask HideAsync(CancellationToken token = default)
        {
            gameObject.SetActive(false);
            return UniTask.CompletedTask;
        }
    }
}