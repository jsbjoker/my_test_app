using System.Threading;
using Cysharp.Threading.Tasks;

namespace Modules.StateMachine
{
    public interface IState
    {
        UniTask EnterAsync(CancellationToken token = default);
        UniTask EnterAsync<T>(T data, CancellationToken token = default);
        UniTask ExitAsync(CancellationToken token = default);
    }
}