namespace Modules.Entities
{
    public interface IEntityContainer<in T> where T : IEntity
    {
        bool TryGetEntity<TComponent>(out TComponent component) where TComponent : T;
        TComponent GetEntity<TComponent>() where TComponent : T;
        void AddEntity<TComponent>(TComponent entity) where TComponent : T;
        void ReplaceEntity<TComponent>(TComponent entity) where TComponent : T;
        void RemoveEntity<TComponent>() where TComponent : T;
    }
}