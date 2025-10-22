using System.Threading;
using Cysharp.Threading.Tasks;

namespace Modules.StateMachine
{
    public interface IStateMachine<out TState> where TState : IState
    {
        TState CurrentState { get; }
        UniTask EnterStateAsync<TKey>(CancellationToken token = default);
        UniTask EnterStateAsync<TKey, TData>(TData data, CancellationToken token = default);
    }
}