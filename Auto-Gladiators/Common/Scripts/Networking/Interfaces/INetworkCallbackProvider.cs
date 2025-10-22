using System;
using Mirror;
using UniRx;

namespace Auto_Gladiators.Common.Scripts.Networking
{
    public interface INetworkCallbackProvider
    {
        public IObservable<Unit> OnClientConnected { get; }
        public IObservable<Unit> OnClientDisconnected { get; }
        public IObservable<Unit> OnClientStarted { get; }
        public IObservable<Unit> OnHostStarted { get; }
        public IObservable<Unit> OnServerStarted { get; }
        public IObservable<Unit> OnServerStopped { get; }
        public IObservable<Unit> OnHostStopped { get; }
        public IObservable<Unit> OnClientStopped { get; }
        public IObservable<NetworkConnectionToClient> OnServerConnected { get; }
        public IObservable<NetworkConnectionToClient> OnServerDisconnected { get; }
    }
}