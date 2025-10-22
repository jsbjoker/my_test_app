namespace Modules.Networking
{
    public readonly struct ServerMessageCallback<TMessage> where TMessage : INetworkMessage
    {
        public TMessage Message { get; }
        public int ConnectionId { get; }

        public ServerMessageCallback(TMessage message, int connectionId)
        {
            Message = message;
            ConnectionId = connectionId;
        }

        public ServerMessageCallback<TTarget> ToTarget<TTarget>() where TTarget : TMessage
        {
            return new ServerMessageCallback<TTarget>((TTarget)Message, ConnectionId);
        }
    }
}