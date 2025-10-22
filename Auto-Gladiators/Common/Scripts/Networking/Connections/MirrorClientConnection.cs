using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Mirror;
using Modules.Networking;
using UniRx;

namespace Auto_Gladiators.Common.Scripts.Networking
{
    public sealed class MirrorClientConnection : IClientConnection
    {
        private readonly NetworkConnectionToServer _connection;
        private readonly IClientNetworking _clientNetworking;
        
        public bool IsActive => _connection is { isReady: true };

        public MirrorClientConnection(NetworkConnectionToServer connection, IClientNetworking clientNetworking)
        {
            _connection = connection;
            _clientNetworking = clientNetworking;
        }

        public UniTask SendAsync<T>(T message, CancellationToken token = default) where T : struct, INetworkMessage
        {
            _connection.Send(message);
            return UniTask.CompletedTask;
        }

        public async UniTask<TResult> SendAsync<TMessage, TResult>(TMessage message, CancellationToken token = default) 
            where TMessage : struct, INetworkMessage where TResult : INetworkMessage
        {
            var waitTask = WaitMessage<TResult>(token);
            
            _connection.Send(message);

            return await waitTask;
        }

        public async UniTask<TResult> WaitMessage<TResult>(CancellationToken token = default) where TResult : INetworkMessage
        {
            var tcs = new UniTaskCompletionSource<TResult>();
            _clientNetworking.OnHandleMessage<TResult>()
                .First()
                .Subscribe(result => { tcs.TrySetResult(result); });
            return await tcs.Task;
        }
    }
}