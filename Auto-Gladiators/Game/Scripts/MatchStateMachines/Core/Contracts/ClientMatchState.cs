using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public abstract class ClientMatchState : MatchState
    {
        private readonly IClientNetworking _clientNetworking;

        protected ClientMatchState(IClientNetworking clientNetworking)
        {
            _clientNetworking = clientNetworking;
        }

        protected UniTask SendStateReadyAsync(CancellationToken token = default) => _clientNetworking.Connection.SendAsync(new MatchStateMsg(State), token);
    }
}