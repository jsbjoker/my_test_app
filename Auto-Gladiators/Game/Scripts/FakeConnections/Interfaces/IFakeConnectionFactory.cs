using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.FakeConnections
{
    public interface IFakeConnectionFactory
    {
        IServerConnection CreateFakeConnection();
    }
}