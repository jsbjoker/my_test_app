using UniRx;

namespace Modules.Storages
{
    public interface IStorage<TKey, TValue>
    {
        IReadOnlyReactiveDictionary<TKey, TValue> Items { get; }
        TValue this[TKey key] { get; }
        void Add(TKey key, TValue value);
        void Remove(TKey key);
    }
}