using System;
using Auto_Gladiators.Common.Scripts.Authentications.Messages;
using Auto_Gladiators.Common.Scripts.Messages;
using Auto_Gladiators.Game.Scripts.MatchStateMachines;
using Modules.Networking;
using UniRx;

namespace Auto_Gladiators.Common.Scripts.MessageRegistrars
{
    public class ServerMessageRegistrator : IDisposable
    {
        private readonly INetworkingFacade _networkingFacade;
        private readonly CompositeDisposable _disposable = new();

        private IServerNetworking ServerNetworking => _networkingFacade.ServerNetworking;

        public ServerMessageRegistrator(INetworkingFacade networkingFacade)
        {
            _networkingFacade = networkingFacade;
            networkingFacade.ServerNetworking.OnMessageRegister
                .Subscribe(RegisterMessages)
                .AddTo(_disposable);
            networkingFacade.ServerNetworking.OnMessageUnRegister
                .Subscribe(UnRegisterMessages)
                .AddTo(_disposable);
        }


        private void RegisterMessages(Unit _)
        {
            ServerNetworking.RegisterHandler<AuthMsg>();
            ServerNetworking.RegisterHandler<ClientReadyMsg>();
            ServerNetworking.RegisterHandler<MatchStateMsg>();
            ServerNetworking.RegisterHandler<PlayerSelectMsg>();
        }

        private void UnRegisterMessages(Unit _)
        {
            ServerNetworking.UnRegisterHandler<AuthMsg>();
            ServerNetworking.UnRegisterHandler<ClientReadyMsg>();
            ServerNetworking.UnRegisterHandler<MatchStateMsg>();
            ServerNetworking.UnRegisterHandler<PlayerSelectMsg>();
        }

        public void Dispose()
        {
            _disposable?.Dispose();
        }
    }
}