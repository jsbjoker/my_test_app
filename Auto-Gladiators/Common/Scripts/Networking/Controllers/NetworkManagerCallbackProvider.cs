using System;
using Mirror;
using UniRx;

namespace Auto_Gladiators.Common.Scripts.Networking
{
    public class NetworkManagerCallbackProvider : NetworkManager, INetworkCallbackProvider
    {
        private readonly Subject<Unit> _onClientConnected = new();
        private readonly Subject<Unit> _onClientDisconnected = new();
        private readonly Subject<Unit> _onStartClient = new();
        private readonly Subject<Unit> _onStartHost = new();
        private readonly Subject<Unit> _onStartServer = new();
        private readonly Subject<Unit> _onStopServer = new();
        private readonly Subject<Unit> _onStopHost = new();
        private readonly Subject<Unit> _onStopClient = new();
        private readonly Subject<NetworkConnectionToClient> _onServerConnect = new();
        private readonly Subject<NetworkConnectionToClient> _onServerDisconnect = new();

        public IObservable<Unit> OnClientConnected => _onClientConnected;
        public IObservable<Unit> OnClientDisconnected => _onClientDisconnected;
        public IObservable<Unit> OnClientStarted => _onStartClient;
        public IObservable<Unit> OnHostStarted => _onStartHost;
        public IObservable<Unit> OnServerStarted => _onStartServer;
        public IObservable<Unit> OnServerStopped => _onStopServer;
        public IObservable<Unit> OnHostStopped => _onStopServer;
        public IObservable<Unit> OnClientStopped => _onStopClient;
        public IObservable<NetworkConnectionToClient> OnServerConnected => _onServerConnect;
        public IObservable<NetworkConnectionToClient> OnServerDisconnected => _onServerDisconnect;
        
        public override void OnClientConnect()
        {
            _onClientConnected?.OnNext(default);
        }

        public override void OnClientDisconnect()
        {
            _onClientDisconnected?.OnNext(default);
        }

        public override void OnStartClient()
        {
            _onStartClient?.OnNext(default);
        }

        public override void OnStartHost()
        {
            _onStartHost?.OnNext(default);
        }

        public override void OnStartServer()
        {
            _onStartServer?.OnNext(default);
        }

        public override void OnServerConnect(NetworkConnectionToClient conn)
        {
            _onServerConnect?.OnNext(conn);
        }

        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            _onServerDisconnect?.OnNext(conn);
        }

        public override void OnStopServer()
        {
            _onStopServer?.OnNext(default);
        }

        public override void OnStopHost()
        {
            _onStopHost?.OnNext(default);
        }

        public override void OnStopClient()
        {
            _onStopClient?.OnNext(default);
        }
    }
}