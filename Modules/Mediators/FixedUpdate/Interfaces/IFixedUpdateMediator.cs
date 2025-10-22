namespace Modules.Mediators.FixedUpdate
{
    public interface IFixedUpdateMediator
    {
        void AddFixedUpdatable(IFixedUpdatable fixedUpdatable);
        void RemoveFixedUpdatable(IFixedUpdatable fixedUpdatable);
    }
}