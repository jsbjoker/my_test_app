using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Modules.StateMachine;
using Zenject;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public sealed class GameStateMachine : DefaultStateMachine<IGameState>, IInitializable, IGameStateMachine
    {
        private readonly IArgsProvider _argsProvider;

        public GameStateMachine(List<IGameState> states, IArgsProvider argsProvider) : base(states.Cast<IInitializableState>())
        {
            _argsProvider = argsProvider;
        }

        public void Initialize()
        {
            var args = _argsProvider.GetArgs();
            if (args.Contains(Arguments.Client))
            {
                EnterStateAsync<ClientInitState>().Forget();
            }
        }
    }
}