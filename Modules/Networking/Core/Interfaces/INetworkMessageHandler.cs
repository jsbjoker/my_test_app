namespace Modules.Networking
{
    public interface INetworkMessageHandler
    {
        void RegisterHandler<TMessage>() where TMessage : struct, INetworkMessage;
        void UnRegisterHandler<TMessage>() where TMessage : struct, INetworkMessage;
    }
}