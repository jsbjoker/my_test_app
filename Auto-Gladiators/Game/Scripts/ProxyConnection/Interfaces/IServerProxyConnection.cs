using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.ProxyConnection
{
    public interface IServerProxyConnection : IServerConnection
    {
        void ReplaceConnection(IServerConnection connection);
    }
}