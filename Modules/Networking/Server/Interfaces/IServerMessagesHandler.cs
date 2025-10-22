using System;

namespace Modules.Networking
{
    public interface IServerMessagesHandler : INetworkMessageHandler
    {
        IObservable<ServerMessageCallback<TMessage>> OnHandleMessage<TMessage>() where TMessage : INetworkMessage;
    }
}