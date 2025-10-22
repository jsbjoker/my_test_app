using Modules.Networking;
using UniRx;

namespace Auto_Gladiators.Common.Scripts.Networking
{
    public interface IServerConnectionStorage
    {
        IReadOnlyReactiveDictionary<int, IServerConnection> Connections { get; }
    }
}