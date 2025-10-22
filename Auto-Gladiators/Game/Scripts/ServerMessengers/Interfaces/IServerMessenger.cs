using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.ServerMessengers
{
    public interface IServerMessenger
    {
        UniTask SendAllAsync<TMessage>(TMessage message, CancellationToken token = default, params string[] excepts) 
            where TMessage : struct, INetworkMessage;

        UniTask<SendResult<TResult>[]> SendAllAsync<TMessage, TResult>(TMessage message,
            CancellationToken token = default, params string[] excepts) where TMessage : struct, INetworkMessage
            where TResult : INetworkMessage;
    }
}