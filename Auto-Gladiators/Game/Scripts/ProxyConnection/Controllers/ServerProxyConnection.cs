using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.ProxyConnection
{
    public class ServerProxyConnection : IServerProxyConnection
    {
        private readonly IServerConnection _fakeConnection;
        private IServerConnection _serverConnection;
        
        public int ConnId => _serverConnection.ConnId;
        public bool IsActive => _serverConnection.IsActive;
        

        public ServerProxyConnection(IServerConnection serverConnection, IServerConnection fakeConnection)
        {
            _serverConnection = serverConnection;
            _fakeConnection = fakeConnection;
        }
        
        public void ReplaceConnection(IServerConnection newConnection)
        {
            _serverConnection = newConnection;
        }
        
        public UniTask SendAsync<TMessage>(TMessage message, CancellationToken token = default)
            where TMessage : struct, INetworkMessage
        {
            return _serverConnection.IsActive ? _serverConnection.SendAsync(message, token) : _fakeConnection.SendAsync(message, token);
        }

        public UniTask<TResult> SendAsync<TMessage, TResult>(TMessage message, CancellationToken token = default)
            where TMessage : struct, INetworkMessage where TResult : INetworkMessage
        {
            return _serverConnection.IsActive 
                ? _serverConnection.SendAsync<TMessage, TResult>(message, token) 
                : _fakeConnection.SendAsync<TMessage, TResult>(message, token);
        }

        public UniTask<TResult> WaitMessage<TResult>(CancellationToken token = default) where TResult : INetworkMessage
        {
            return _serverConnection.IsActive 
                ? _serverConnection.WaitMessage<TResult>(token) 
                : _fakeConnection.WaitMessage<TResult>(token);
        }
    }
}