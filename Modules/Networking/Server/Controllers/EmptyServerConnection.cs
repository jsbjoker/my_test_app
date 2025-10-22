using System.Threading;
using Cysharp.Threading.Tasks;

namespace Modules.Networking.Server
{
    public sealed class EmptyServerConnection : IServerConnection
    {
        public bool IsActive => false;
        
        public int ConnId { get; } = UnityEngine.Random.Range(0, int.MaxValue);

        public UniTask SendAsync<TMessage>(TMessage message, CancellationToken token = default) where TMessage : struct, INetworkMessage
        {
            return UniTask.CompletedTask;
        }

        public UniTask<TResult> SendAsync<TMessage, TResult>(TMessage message, CancellationToken token = default) where TMessage : struct, INetworkMessage where TResult : INetworkMessage
        {
            return WaitMessage<TResult>(token);
        }

        public UniTask<TResult> WaitMessage<TResult>(CancellationToken token = default) where TResult : INetworkMessage
        {
            return UniTask.FromResult((TResult)default);
        }
    }
}