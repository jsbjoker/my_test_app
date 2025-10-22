namespace Modules.Collections.SafeList
{
    internal struct SafeListPending<T>
    {
        internal T Element { get; }
        internal ESafeListAction Action { get; }
        internal int Index { get; }

        public SafeListPending(ESafeListAction action, T element = default, int index = -1)
        {
            Element = element;
            Action = action;
            Index = index;
        }
    }
}