using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.FakeConnections
{
    public interface IAnswerMock
    {
        bool CanAnswer<TAnswer>() where TAnswer : INetworkMessage;
        INetworkMessage GetAnswer();
    }
}