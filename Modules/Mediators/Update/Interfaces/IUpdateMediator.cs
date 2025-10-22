namespace Modules.Mediators.Update
{
    public interface IUpdateMediator
    {
        void AddUpdatable(IUpdatable fixedUpdatable);
        void RemoveUpdatable(IUpdatable fixedUpdatable);
    }
}