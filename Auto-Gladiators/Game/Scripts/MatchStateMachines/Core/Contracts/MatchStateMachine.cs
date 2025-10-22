using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Contexts;
using Modules.StateMachine;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public abstract class MatchStateMachine : DefaultStateMachine<IMatchState>, IContextInitializable
    {
        protected MatchStateMachine(IEnumerable<IMatchState> states) : base(states.Cast<IInitializableState>())
        {
        }

        public abstract UniTask InitializeAsync(CancellationToken token = default);
    }
}