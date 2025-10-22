using Auto_Gladiators.Game.Scripts.Characters;
using Auto_Gladiators.Game.Scripts.MatchStateMachines;
using Modules.Extensions;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.FakeConnections
{
    public class SelectCharacterMock : IAnswerMock
    {
        private readonly ServerMatchStateMachine _stateMachine;
        private readonly IMatchCharactersProvider _provider;

        public SelectCharacterMock(ServerMatchStateMachine stateMachine, IMatchCharactersProvider provider)
        {
            _stateMachine = stateMachine;
            _provider = provider;
        }

        public bool CanAnswer<TAnswer>() where TAnswer : INetworkMessage
        {
            return _stateMachine.CurrentState.State == EMatchState.SelectCharacter &&
                   typeof(TAnswer) == typeof(PlayerSelectMsg);
        }

        public INetworkMessage GetAnswer()
        {
            return new PlayerSelectMsg()
            {
                Character = (int) _provider.GetMatchCharacters().GetRandom()
            };
        }
    }
}