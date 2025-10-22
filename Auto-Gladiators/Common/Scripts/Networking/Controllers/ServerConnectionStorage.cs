using System;
using Mirror;
using Modules.Loggers;
using Modules.Networking;
using UniRx;

namespace Auto_Gladiators.Common.Scripts.Networking
{
    public class ServerConnectionStorage : IServerConnectionStorage, IDisposable
    {
        private readonly IServerNetworking _serverNetworking;
        private readonly ILogger _logger;
        private readonly ReactiveDictionary<int, IServerConnection> _connections = new();
        private readonly CompositeDisposable _disposable = new();

        public IReadOnlyReactiveDictionary<int, IServerConnection> Connections => _connections;

        public ServerConnectionStorage(INetworkCallbackProvider provider, IServerNetworking serverNetworking, ILogger logger)
        {
            _serverNetworking = serverNetworking;
            _logger = logger;
            provider.OnServerConnected.Subscribe(HandleClientConnect).AddTo(_disposable);
            provider.OnServerDisconnected.Subscribe(HandleClientDisconnect).AddTo(_disposable);
        }

        private void HandleClientConnect(NetworkConnectionToClient conn)
        {
            conn.isReady = true;
            _connections.Add(conn.connectionId, new MirrorServerConnection(conn, _serverNetworking));
            _logger.Log(nameof(ServerConnectionStorage), "Added connection for id: " + conn.connectionId);
        }
        
        private void HandleClientDisconnect(NetworkConnectionToClient conn)
        {
            _connections.Remove(conn.connectionId);
            _logger.Log(nameof(ServerConnectionStorage), "Remove connection for id: " + conn.connectionId);
        }

        public void Dispose()
        {
            _disposable?.Dispose();
        }
    }
}