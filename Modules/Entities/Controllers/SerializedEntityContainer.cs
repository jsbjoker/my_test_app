using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Modules.Entities
{
    public abstract class SerializedEntityContainer<TK> : MonoBehaviour, IEntity, IEntityContainer<TK> where TK : IEntity
    {
        private sealed class InternalContainer : EntityContainer<TK> {}
        
        [SerializeField] private List<SerializedEntity> _entities;
        private readonly InternalContainer _container = new();

        private void Awake()
        {
            foreach (var entity in _entities.Cast<TK>())
            {
                _container.AddEntity(entity);
            }
        }

        public bool TryGetEntity<T>(out T component) where T : TK
        {
            var result = _container.TryGetEntity(out T comp);
            component = comp;
            return result;
        }

        public TComponent GetEntity<TComponent>() where TComponent : TK => _container.GetEntity<TComponent>();
        public void AddEntity<TComponent>(TComponent entity) where TComponent : TK => _container.AddEntity(entity);
        public void ReplaceEntity<TComponent>(TComponent entity) where TComponent : TK => _container.ReplaceEntity(entity);
        public void RemoveEntity<TComponent>() where TComponent : TK => _container.RemoveEntity<TComponent>();
    }
}