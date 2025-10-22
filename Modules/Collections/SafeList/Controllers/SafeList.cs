using System.Collections;
using System.Collections.Generic;

namespace Modules.Collections.SafeList
{
    public sealed class SafeList<T> : ISafeList<T>
    {
        private readonly List<T> _elements;
        private readonly List<SafeListPending<T>> _pendingElements = new ();

        private bool _clearRequested;

        public int Count => _elements.Count;

        public bool IsReadOnly => false;

        public T this[int index]
        {
            get => _elements[index];
            set => _elements[index] = value;
        }

        public IEnumerator<T> GetEnumerator() => _elements.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public SafeList(IEnumerable<T> elements) => _elements = new List<T>(elements);
        public SafeList(List<T> elements) => _elements = elements ?? new List<T>();
        public SafeList() => _elements = new List<T>();

        /// <summary>
        /// Применяет все отложенные изменения
        /// </summary>
        public void ApplyPending()
        {
            if (_clearRequested)
            {
                _elements.Clear();
                _clearRequested = false;
            }

            if (_pendingElements.Count == 0) return;

            foreach (var pending in _pendingElements)
            {
                switch (pending.Action)
                {
                    case ESafeListAction.Add:
                        _elements.Add(pending.Element);
                        break;

                    case ESafeListAction.Remove:
                        _elements.Remove(pending.Element);
                        break;

                    case ESafeListAction.Insert:
                        if (pending.Index >= 0 && pending.Index <= _elements.Count)
                            _elements.Insert(pending.Index, pending.Element);
                        break;

                    case ESafeListAction.RemoveAt:
                        if (pending.Index >= 0 && pending.Index < _elements.Count)
                            _elements.RemoveAt(pending.Index);
                        break;
                }
            }

            _pendingElements.Clear();
        }

        public void Add(T item) =>
            _pendingElements.Add(new SafeListPending<T>(ESafeListAction.Add, item));

        public void Clear()
        {
            _clearRequested = true;
            _pendingElements.Clear();
        }

        public bool Contains(T item) => _elements.Contains(item);

        public void CopyTo(T[] array, int arrayIndex) => _elements.CopyTo(array, arrayIndex);

        public bool Remove(T item)
        {
            _pendingElements.Add(new SafeListPending<T>(ESafeListAction.Remove, item));
            return true;
        }

        public int IndexOf(T item) => _elements.IndexOf(item);

        public void Insert(int index, T item) =>
            _pendingElements.Add(new SafeListPending<T>(ESafeListAction.Insert, item, index));

        public void RemoveAt(int index) =>
            _pendingElements.Add(new SafeListPending<T>(ESafeListAction.RemoveAt, index: index));
    }
}