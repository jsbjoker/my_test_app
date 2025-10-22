using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public interface IMatchStateMessage : INetworkMessage
    {
        EMatchState State { get; }
    }
}