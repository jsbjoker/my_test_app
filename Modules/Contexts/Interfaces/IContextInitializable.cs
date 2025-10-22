using System.Threading;
using Cysharp.Threading.Tasks;

namespace Modules.Contexts
{
    public interface IContextInitializable
    {
        UniTask InitializeAsync(CancellationToken token = default);
    }
}