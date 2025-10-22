using System.Threading;
using Cysharp.Threading.Tasks;
using Mirror;
using Modules.Networking;
using UniRx;

namespace Auto_Gladiators.Common.Scripts.Networking
{
    public sealed class MirrorServerConnection : IServerConnection
    {
        private readonly NetworkConnectionToClient _connection;
        private readonly IServerNetworking _serverNetworking;

        public int ConnId => _connection.connectionId;
        public bool IsActive => _connection is { isReady: true };

        public MirrorServerConnection(NetworkConnectionToClient connection, IServerNetworking serverNetworking)
        {
            _connection = connection;
            _serverNetworking = serverNetworking;
        }

        public UniTask SendAsync<T>(T message, CancellationToken token = default) where T : struct, INetworkMessage
        {
            _connection.Send(message);
            return UniTask.CompletedTask;
        }
        
        public async UniTask<TResult> SendAsync<TMessage, TResult>(TMessage message, CancellationToken token = default) 
            where TMessage : struct, INetworkMessage where TResult : INetworkMessage
        {
            var waitMessageTask = WaitMessage<TResult>(token);
            _connection.Send(message);
            return await waitMessageTask;
        }
        
        public async UniTask<TResult> WaitMessage<TResult>(CancellationToken token = default) where TResult : INetworkMessage
        {
            var tcs = new UniTaskCompletionSource<TResult>();
            _serverNetworking.OnHandleMessage<TResult>()
                .Where(x => x.ConnectionId == _connection.connectionId)
                .First()
                .Subscribe(result => { tcs.TrySetResult(result.Message); });
            return await tcs.Task;
        }
    }
}