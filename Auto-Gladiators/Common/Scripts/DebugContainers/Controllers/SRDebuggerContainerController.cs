using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Mediators.Disposables;
using Modules.Mediators.Initialize;

namespace Auto_Gladiators.Common.Scripts.DebugContainers
{
    public class SRDebuggerContainerController : IInitializeListener, IDisposeListener
    {
        private readonly List<IDebugContainer> _containers;

        public SRDebuggerContainerController(List<IDebugContainer> containers)
        {
            _containers = containers;
        }

        public UniTask InitializeAsync(CancellationToken token = default)
        {
            foreach (var container in _containers)
            {
                SRDebug.Instance.AddOptionContainer(container);
            }
            return UniTask.CompletedTask;
        }

        public void Dispose()
        {
            if (SRDebug.Instance == null)
                return;
            foreach (var cheatsContainer in _containers)
            { 
                SRDebug.Instance.RemoveOptionContainer(cheatsContainer);
            }
        }
    }
}