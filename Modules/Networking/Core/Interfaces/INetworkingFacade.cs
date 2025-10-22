namespace Modules.Networking
{
    public interface INetworkingFacade
    {
        IClientNetworking ClientNetworking { get; }
        IServerNetworking ServerNetworking { get; }
    }
}