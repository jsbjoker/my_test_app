using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.ServerMessengers
{
    public struct SendResult<TResult> where TResult : INetworkMessage
    {
        public string PlayerId { get; }
        public TResult Result { get; }

        public SendResult(string playerId, TResult result)
        {
            PlayerId = playerId;
            Result = result;
        }
    }
}