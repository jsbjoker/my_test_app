using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Mirror;
using Modules.Loggers;
using Modules.Networking;
using UniRx;

namespace Auto_Gladiators.Common.Scripts.Networking
{
    public class ServerMirrorNetworking : IServerNetworking
    {
        private readonly Subject<ServerMessageCallback<INetworkMessage>> _handleMessageSubject = new();
        private readonly Subject<Unit> _messageRegisterSubject = new();
        private readonly Subject<Unit> _messageUnRegisterSubject = new();
        private readonly NetworkManagerCallbackProvider _provider;
        private readonly ILogger _logger;
        
        public EConnectionMode ConnectionMode { get; private set; }
        public int MaxConnections => _provider.maxConnections;
        public bool IsActive { get; private set; }

        public IObservable<Unit> OnStart => _provider.OnServerStarted;
        public IObservable<Unit> OnStop => _provider.OnServerStopped;
        public IObservable<Unit> OnMessageRegister => _messageRegisterSubject;
        public IObservable<Unit> OnMessageUnRegister => _messageUnRegisterSubject;
        public IObservable<ServerMessageCallback<TMessage>> OnHandleMessage<TMessage>() where TMessage : INetworkMessage
            => _handleMessageSubject.Where(x => x.Message is TMessage)
                .Select(x => x.ToTarget<TMessage>());

        public ServerMirrorNetworking(NetworkManagerCallbackProvider provider, ILogger logger)
        {
            _provider = provider;
            _logger = logger;
        }
        
        public async UniTask StartServerAsync(ServerInitInfo serverInitInfo, CancellationToken token = default)
        {
            if (_provider.transport is PortTransport portTransport)
            {
                portTransport.Port = ushort.Parse(serverInitInfo.Port);
            }
            
            ConnectionMode = serverInitInfo.ServerMode;

            _provider.networkAddress = serverInitInfo.Address;
            _provider.maxConnections = serverInitInfo.MaxConnections;

            UniTask targetTask;
            
            _messageRegisterSubject?.OnNext(default);

            if (serverInitInfo.ServerMode.HasFlag(EConnectionMode.Host))
            {
                targetTask = _provider.OnHostStarted.First().ToUniTask(cancellationToken: token);
                _provider.StartHost();
            }
            else
            {
                targetTask = _provider.OnServerStarted.First().ToUniTask(cancellationToken: token);
                _provider.StartServer();
            }

            await targetTask;
            IsActive = true;
            _logger.Log(nameof(ServerMirrorNetworking),$"Start server by: address {serverInitInfo.Address}, port: {serverInitInfo.Port}, mode: {serverInitInfo.ServerMode.ToString()}");
        }

        public async UniTask StopServerAsync(CancellationToken token = default)
        {
            if (!_provider.isNetworkActive) return;
            
            _messageUnRegisterSubject?.OnNext(default);

            IsActive = false;
            
            UniTask targetTask;
            
            if (ConnectionMode.HasFlag(EConnectionMode.Host))
            {
                targetTask = _provider.OnHostStopped.First().ToUniTask(cancellationToken: token);
                _provider.StopHost();
            }
            else
            {
                targetTask = _provider.OnServerStopped.First().ToUniTask(cancellationToken: token);
                _provider.StopServer();
            }
            
            await targetTask;
            ConnectionMode = default;
            _logger.Log(nameof(ServerMirrorNetworking),$"Stop {ConnectionMode.ToString()}");
        }
        
        public void RegisterHandler<TMessage>() where TMessage : struct, INetworkMessage
        {
            NetworkServer.RegisterHandler<TMessage>(HandleMessageInternal);
        }

        public void UnRegisterHandler<TMessage>() where TMessage : struct, INetworkMessage
        {
            NetworkServer.UnregisterHandler<TMessage>();
        }

        private void HandleMessageInternal<TMessage>(NetworkConnectionToClient conn, TMessage message)
            where TMessage : struct, INetworkMessage
        {
            _handleMessageSubject?.OnNext(new ServerMessageCallback<INetworkMessage>(message, conn.connectionId));
        }
    }
}