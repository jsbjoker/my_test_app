using System.Collections.Generic;
using System.Threading;
using Auto_Gladiators.Game.Scripts.Players;
using Cysharp.Threading.Tasks;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.ServerMessengers
{
    public class ServerMessenger : IServerMessenger
    {
        private readonly IServerPlayerStorage _playerStorage;

        public ServerMessenger(IServerPlayerStorage playerStorage)
        {
            _playerStorage = playerStorage;
        }

        public async UniTask SendAllAsync<TMessage>(TMessage message, CancellationToken token = default, params string[] excepts)
            where TMessage : struct, INetworkMessage
        {
            await UniTask.WhenAll(_playerStorage.Items.Values.Select(x => x.GetEntity<IServerConnection>().SendAsync(message, token)));
        }

        public async UniTask<SendResult<TResult>[]> SendAllAsync<TMessage, TResult>(TMessage message, CancellationToken token = default, params string[] excepts)
            where TMessage : struct, INetworkMessage where TResult : INetworkMessage
        {
            return await UniTask.WhenAll(_playerStorage.Items.Select(x =>
                SendToPlayerAsync<TMessage, TResult>(message, x, token)));
        }

        private async UniTask<SendResult<TResult>> SendToPlayerAsync<TMessage, TResult>(TMessage message, KeyValuePair<string, IPlayer> player, CancellationToken token = default)
            where TMessage : struct, INetworkMessage where TResult : INetworkMessage
        {
            var result = await player.Value.GetEntity<IServerConnection>().SendAsync<TMessage, TResult>(message, token);
            return new SendResult<TResult>(player.Key, result);
        }
    }
}