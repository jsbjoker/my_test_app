using System;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    [Serializable]
    public struct PlayersWaitsMsg : INetworkMessage
    {
        public int Current;
        public int Target;

        public PlayersWaitsMsg(int current, int target)
        {
            Current = current;
            Target = target;
        }
    }
}