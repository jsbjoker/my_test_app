using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Modules.StateMachine
{
    public abstract class DefaultState : IInitializableState
    {
        protected IStateMachine<IState> StateMachine { get; private set; }
        
        public void Initialize(IStateMachine<IState> gsm)
        {
            StateMachine = gsm;
        }
        
        public virtual UniTask EnterAsync(CancellationToken token = default) => throw new NotImplementedException();
        public virtual UniTask EnterAsync<T>(T data, CancellationToken token = default) => throw new NotImplementedException();
        public virtual UniTask ExitAsync(CancellationToken token = default) => UniTask.CompletedTask;

        protected TResult GetData<TData, TResult>(TData data)
        {
            if (data is TResult result)
            {
                return result;
            }
            throw new ArgumentException($"State: {GetType().Name} required data: {typeof(TResult).Name}, but receive: {data.GetType().Name}");
        }
    }
}