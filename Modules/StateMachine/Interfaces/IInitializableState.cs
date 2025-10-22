namespace Modules.StateMachine
{
    public interface IInitializableState : IState
    {
        void Initialize(IStateMachine<IState> gsm);
    }
}