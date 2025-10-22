using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Contexts;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public class ServerMatchStateMachine : MatchStateMachine, IContextInitializable
    {
        public ServerMatchStateMachine(List<IMatchState> states) : base(states)
        {
        }

        public override async UniTask InitializeAsync(CancellationToken token = default)
        {
            await EnterStateAsync<ServerWaitPlayersState>();
        }
    }
}