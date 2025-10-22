using Auto_Gladiators.Game.Scripts.MatchStateMachines;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.FakeConnections
{
    public class StateMessageMock : IAnswerMock
    {
        private readonly ServerMatchStateMachine _stateMachine;

        public StateMessageMock(ServerMatchStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public bool CanAnswer<TAnswer>() where TAnswer : INetworkMessage
        {
            return typeof(TAnswer) == typeof(MatchStateMsg);
        }

        public INetworkMessage GetAnswer()
        {
            return new MatchStateMsg()
            {
                State = _stateMachine.CurrentState.State
            };
        }
    }
}