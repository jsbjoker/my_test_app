using System.Collections.Generic;

namespace Modules.Collections.SafeList
{
    public interface ISafeList<T> : IList<T>, IReadOnlyList<T>
    {
        void ApplyPending();
    }
}