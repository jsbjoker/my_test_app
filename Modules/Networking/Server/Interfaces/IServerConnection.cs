namespace Modules.Networking
{
    public interface IServerConnection : INetworkConnection
    {
        int ConnId { get; }
    }
}