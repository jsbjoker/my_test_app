using System;

namespace Modules.Networking
{
    public interface IClientMessagesHandler : INetworkMessageHandler
    {
        IObservable<TMessage> OnHandleMessage<TMessage>() where TMessage : INetworkMessage;
    }
}