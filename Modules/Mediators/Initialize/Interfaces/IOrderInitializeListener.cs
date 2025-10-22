using System.Threading;
using Cysharp.Threading.Tasks;

namespace Modules.Mediators.Initialize
{
    public interface IOrderInitializeListener
    {
        int Order { get; }
        UniTask InitializeAsync(CancellationToken token = default);
    }
}