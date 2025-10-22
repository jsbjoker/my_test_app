using System;
using System.Collections.Generic;
using Auto_Gladiators.Common.Scripts.Authentications.Messages;
using Auto_Gladiators.Common.Scripts.Messages;
using Auto_Gladiators.Common.Scripts.Networking;
using Auto_Gladiators.Game.Scripts.ProxyConnection;
using Modules.Factories;
using Modules.Mediators.Disposables;
using Modules.Networking;
using UniRx;
using ILogger = Modules.Loggers.ILogger;

namespace Auto_Gladiators.Game.Scripts.Players
{
    public class ServerPlayerInitializer : IDisposeListener
    {
        private readonly IFactory<IPlayer, PlayerServerCreationContext> _playerFactory;
        private readonly IServerPlayerStorage _storage;
        private readonly ILogger _logger;
        private readonly CompositeDisposable _disposable = new();

        public ServerPlayerInitializer(IFactory<IPlayer, PlayerServerCreationContext> playerFactory,
            IServerConnectionStorage connectionStorage, IServerPlayerStorage storage, ILogger logger)
        {
            _playerFactory = playerFactory;
            _storage = storage;
            _logger = logger;
            connectionStorage.Connections.ObserveAdd().Subscribe(HandleServerAddConnection).AddTo(_disposable);
        }

        private async void HandleServerAddConnection(DictionaryAddEvent<int, IServerConnection> callback)
        {
            try
            {
                var authMsg = await callback.Value.SendAsync<GetAuthMsg, AuthMsg>(default);
                await callback.Value.SendAsync<AuthResultMsg, ClientReadyMsg>(new AuthResultMsg(true));

                if (!_storage.Items.TryGetValue(authMsg.PlayerId, out IPlayer player))
                {
                    _playerFactory.Create(new PlayerServerCreationContext(authMsg.PlayerId, callback.Value));
                    return;
                }

                if (player.TryGetEntity(out IServerProxyConnection conn))
                {
                    conn.ReplaceConnection(callback.Value);
                }
                else
                {
                    throw new KeyNotFoundException("Cannot find " + nameof(IServerProxyConnection));
                }
            }
            catch (OperationCanceledException)
            {
                //ignored
            }
            catch (Exception e)
            {
                _logger.LogException(e);
            }
        }

        public void Dispose()
        {
            _disposable?.Dispose();
        }
    }
}