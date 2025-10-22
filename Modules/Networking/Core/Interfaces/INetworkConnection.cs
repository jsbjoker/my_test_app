using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Entities;

namespace Modules.Networking
{
    public interface INetworkConnection : IEntity
    {
        bool IsActive { get; }
        UniTask SendAsync<TMessage>(TMessage message, CancellationToken token = default) 
            where TMessage : struct, INetworkMessage;
        UniTask<TResult> SendAsync<TMessage, TResult>(TMessage message, CancellationToken token = default) 
            where TMessage : struct, INetworkMessage where TResult : INetworkMessage;
        UniTask<TResult> WaitMessage<TResult>(CancellationToken token = default) where TResult : INetworkMessage;
    }
}