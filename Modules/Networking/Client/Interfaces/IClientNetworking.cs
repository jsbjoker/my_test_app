using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UniRx;

namespace Modules.Networking
{
    public interface IClientNetworking : INetworking, IClientMessagesHandler
    {
        bool IsConnected { get; }
        IObservable<Unit> OnConnect { get; }
        IObservable<Unit> OnDisconnect { get; }
        IClientConnection Connection { get; }
        UniTask ConnectAsync(ClientConnectionInfo clientConnectionInfo, CancellationToken token = default);
        UniTask DisconnectAsync(CancellationToken token = default);
    }
}