using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Entities
{
    public abstract class EntityContainer<T> : IEntityContainer<T>, IEntity where T : IEntity
    {
        readonly Dictionary<Type, T> _components = new();
        private readonly ILogger _logger = Debug.unityLogger;

        protected IReadOnlyDictionary<Type, T> Components => _components;
            
        public bool TryGetEntity<TComponent>(out TComponent component) where TComponent : T
        {
            if (_components.TryGetValue(typeof(TComponent), out T val) && val is TComponent target)
            {
                component = target;
                return true;
            }
            component = default;
            return false;
        }

        public TComponent GetEntity<TComponent>() where TComponent : T
        {
            TryGetEntity(out TComponent targetComponent);
            return targetComponent;
        }

        public void AddEntity<TComponent>(TComponent entity) where TComponent : T
        {
            if (_components.ContainsKey(typeof(TComponent)))
            {
                _logger.LogError(GetType().Name, $"Already contain component: {typeof(TComponent).Name}!");
                throw new ArgumentException();
            }
            _components.Add(typeof(TComponent), entity);
        }

        public void ReplaceEntity<TComponent>(TComponent entity) where TComponent : T
        {
            _components[typeof(TComponent)] = entity;
        }

        public void RemoveEntity<TComponent>() where TComponent : T
        {
            if (_components.ContainsKey(typeof(TComponent)))
            {
                _components.Remove(typeof(TComponent));
            }
        }
    }
}