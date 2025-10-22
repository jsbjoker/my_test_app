using System;
using UniRx;

namespace Modules.Networking
{
    public interface INetworking
    {
        EConnectionMode ConnectionMode { get; }
        IObservable<Unit> OnMessageRegister { get; }
        IObservable<Unit> OnMessageUnRegister { get; }
    }
}