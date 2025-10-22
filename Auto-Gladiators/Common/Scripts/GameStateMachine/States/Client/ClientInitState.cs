using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.StateMachine;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public class ClientInitState : DisposableState, IDisposable, IGameState
    {
        public override UniTask EnterAsync(CancellationToken token = default)
        {
            StateMachine.EnterStateAsync<ClientAuthState>(token).Forget();
            return UniTask.CompletedTask;
        }
    }
}