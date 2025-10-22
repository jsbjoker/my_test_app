using UniRx;

namespace Modules.StateMachine
{
    public abstract class DisposableState : DefaultState
    {
        protected CompositeDisposable StateDisposable = new();

        public virtual void Dispose()
        {
            StateDisposable?.Dispose();
        }
    }
}