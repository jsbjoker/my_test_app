using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Mirror;
using Modules.Networking;
using UniRx;
using ILogger = Modules.Loggers.ILogger;

namespace Auto_Gladiators.Common.Scripts.Networking
{
    public class ClientMirrorNetworking : IClientNetworking, IDisposable
    {
        private readonly Subject<INetworkMessage> _handleMessageSubject = new();
        private readonly Subject<Unit> _messageRegisterSubject = new();
        private readonly Subject<Unit> _messageUnRegisterSubject = new();
        private readonly NetworkManagerCallbackProvider _provider;
        private readonly ILogger _logger;
        private readonly CompositeDisposable _disposable = new();

        public EConnectionMode ConnectionMode => NetworkClient.isConnected && NetworkServer.active ? EConnectionMode.Host : EConnectionMode.Client;
        public bool IsConnected => NetworkClient.isConnected;
        public IClientConnection Connection { get; private set; }

        public IObservable<TMessage> OnHandleMessage<TMessage>() where TMessage : INetworkMessage
            => _handleMessageSubject.OfType<INetworkMessage, TMessage>();
        public IObservable<Unit> OnMessageRegister => _messageRegisterSubject;
        public IObservable<Unit> OnMessageUnRegister => _messageUnRegisterSubject;
        public IObservable<Unit> OnConnect => _provider.OnClientConnected;
        public IObservable<Unit> OnDisconnect => _provider.OnClientDisconnected;
        

        public ClientMirrorNetworking(NetworkManagerCallbackProvider provider, ILogger logger)
        {
            _provider = provider;
            _logger = logger;
            _provider.OnClientStarted.Subscribe(HandlePlayerStarted).AddTo(_disposable);
        }
        
        public async UniTask ConnectAsync(ClientConnectionInfo clientConnectionInfo, CancellationToken token = default)
        {
            var connectionTask = _provider.OnClientConnected.ToUniTask(cancellationToken: token);
            if (_provider.transport is PortTransport portTransport)
            {
                portTransport.Port = ushort.Parse(clientConnectionInfo.Port);
            }
            _messageRegisterSubject?.OnNext(default);
            _provider.StartClient();
            await connectionTask;
            _logger.Log(nameof(ClientMirrorNetworking), $"Start client by: address {clientConnectionInfo.Address}, port: {clientConnectionInfo.Port}");
        }

        public async UniTask DisconnectAsync(CancellationToken token = default)
        {
            _messageUnRegisterSubject?.OnNext(default);
            Connection = null;
            var disconnectTask = _provider.OnClientStopped.First().ToUniTask(cancellationToken: token);
            _provider.StopClient();
            await disconnectTask;
            _logger.Log(nameof(ClientMirrorNetworking), $"Client disconnected");
        }
        
        public void RegisterHandler<TMessage>() where TMessage : struct, INetworkMessage
        {
            NetworkClient.RegisterHandler<TMessage>(HandleMessageInternal);
        }

        public void UnRegisterHandler<TMessage>() where TMessage : struct, INetworkMessage
        {
            NetworkClient.UnregisterHandler<TMessage>();
        }

        private void HandleMessageInternal<TMessage>(TMessage message) where TMessage : struct, INetworkMessage
        {
            _handleMessageSubject?.OnNext(message);
        }

        private void HandlePlayerStarted(Unit _)
        {
            Connection = new MirrorClientConnection(NetworkClient.connection, this);
        }

        public void Dispose()
        {
            _disposable?.Dispose();
        }
    }
}