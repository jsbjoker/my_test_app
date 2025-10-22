using System;
using Cysharp.Threading.Tasks;

namespace Modules.UI
{
    public interface IUIPrefabProvider
    {
        UniTask LoadAsync();
        UniTask<UIView> GetViewAsync(Type type);
    }
}