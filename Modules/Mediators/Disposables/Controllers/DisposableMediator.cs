using System;
using System.Collections.Generic;

namespace Modules.Mediators.Disposables
{
    public class DisposableMediator : IDisposable
    {
        private readonly List<IDisposeListener> _disposeListeners;
        
        public DisposableMediator(List<IDisposeListener> initializeListeners)
        {
            _disposeListeners = initializeListeners;
        }

        public void Dispose()
        {
            foreach (var listener in _disposeListeners)
            {
                listener.Dispose();
            }
        }
    }
}