using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Modules.Contexts
{
    public class ContextInitializer
    {
        private readonly List<IContextInitializable> _listeners;

        public ContextInitializer(List<IContextInitializable> listeners)
        {
            _listeners = listeners;
        }

        public async UniTask InitializeAsync(CancellationToken token = default) 
            => await UniTask.WhenAll(_listeners.Select(x => x.InitializeAsync(token)));
    }
}