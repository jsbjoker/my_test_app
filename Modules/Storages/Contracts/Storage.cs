using System.Collections.Generic;
using UniRx;

namespace Modules.Storages
{
    public abstract class Storage<TKey, TValue> : IStorage<TKey, TValue>
    {
        protected ReactiveDictionary<TKey, TValue> ItemsInternal = new();

        public IReadOnlyReactiveDictionary<TKey, TValue> Items => ItemsInternal;

        public TValue this[TKey key] => ItemsInternal.ContainsKey(key)
            ? ItemsInternal[key]
            : throw new KeyNotFoundException("Cannot find value for: " + key);


        public virtual void Add(TKey key, TValue value)
        {
            ItemsInternal.Add(key, value);
        }

        public virtual void Remove(TKey key)
        {
            ItemsInternal.Remove(key);
        }
    }
}