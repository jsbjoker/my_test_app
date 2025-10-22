using System.Threading;
using Cysharp.Threading.Tasks;

namespace Modules.Mediators.Initialize
{
    public interface IInitializeListener
    {
        UniTask InitializeAsync(CancellationToken token = default);
    }
}