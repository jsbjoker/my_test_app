using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UniRx;

namespace Modules.Networking
{
    public interface IServerNetworking : INetworking, IServerMessagesHandler
    {
        int MaxConnections { get; }
        bool IsActive { get; }
        IObservable<Unit> OnStart { get; }
        IObservable<Unit> OnStop { get; }
        
        UniTask StartServerAsync(ServerInitInfo serverInitInfo, CancellationToken token = default);
        UniTask StopServerAsync(CancellationToken token = default);
    }
}