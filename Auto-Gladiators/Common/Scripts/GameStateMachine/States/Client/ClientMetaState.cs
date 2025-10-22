using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.StateMachine;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public class ClientMetaState : DisposableState, IDisposable, IGameState
    {
        public override UniTask EnterAsync(CancellationToken token = default)
        {
            return UniTask.CompletedTask;
        }
    }
}