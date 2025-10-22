using System;
using System.Threading;
using Auto_Gladiators.Common.Scripts.Authentications;
using Cysharp.Threading.Tasks;
using Modules.StateMachine;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public class ClientAuthState : DisposableState, IDisposable, IGameState
    {
        private readonly IAuth _auth;

        public ClientAuthState(IAuth auth)
        {
            _auth = auth;
        }

        public override async UniTask EnterAsync(CancellationToken token = default)
        {
            await _auth.Login(token);
            StateMachine.EnterStateAsync<ClientLoadingMetaState>(token).Forget();
        }
    }
}