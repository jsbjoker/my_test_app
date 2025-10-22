using System;
using Auto_Gladiators.Common.Scripts.Authentications.Messages;
using Auto_Gladiators.Game.Scripts.MatchStateMachines;
using Modules.Loggers;
using Modules.Networking;
using UniRx;

namespace Auto_Gladiators.Common.Scripts.MessageRegistrars
{
    public class ClientMessageRegistrator : IDisposable
    {
        private readonly INetworkingFacade _networkingFacade;
        private readonly ILogger _logger;
        private readonly CompositeDisposable _disposable = new();

        private IClientNetworking ClientNetworking => _networkingFacade.ClientNetworking;
        
        public ClientMessageRegistrator(INetworkingFacade networkingFacade, ILogger logger)
        {
            _networkingFacade = networkingFacade;
            _logger = logger;
            networkingFacade.ServerNetworking.OnMessageRegister
                .Where(_ => networkingFacade.ServerNetworking.ConnectionMode.HasFlag(EConnectionMode.Client))
                .Merge(networkingFacade.ClientNetworking.OnMessageRegister)
                .Subscribe(RegisterMessages)
                .AddTo(_disposable);
            networkingFacade.ServerNetworking.OnMessageUnRegister
                .Where(_ => networkingFacade.ServerNetworking.ConnectionMode.HasFlag(EConnectionMode.Client))
                .Merge(networkingFacade.ClientNetworking.OnMessageUnRegister)
                .Subscribe(UnRegisterMessages)
                .AddTo(_disposable);
        }


        private void RegisterMessages(Unit _)
        {
            ClientNetworking.RegisterHandler<GetAuthMsg>();
            ClientNetworking.RegisterHandler<AuthResultMsg>();
            ClientNetworking.RegisterHandler<MatchStateMsg>();
            ClientNetworking.RegisterHandler<PlayersWaitsMsg>();
            ClientNetworking.RegisterHandler<MatchConfigurationMsg>();
            ClientNetworking.RegisterHandler<GetSelectsMsg>();
            ClientNetworking.RegisterHandler<InitStateMsg>();
            
            _logger.Log(nameof(ClientMessageRegistrator), "Client messages register");
        }

        private void UnRegisterMessages(Unit _)
        {
            ClientNetworking.UnRegisterHandler<GetAuthMsg>();
            ClientNetworking.UnRegisterHandler<AuthResultMsg>();
            ClientNetworking.UnRegisterHandler<MatchStateMsg>();
            ClientNetworking.UnRegisterHandler<PlayersWaitsMsg>();
            ClientNetworking.UnRegisterHandler<MatchConfigurationMsg>();
            ClientNetworking.UnRegisterHandler<GetSelectsMsg>();
            ClientNetworking.UnRegisterHandler<InitStateMsg>();
            
            _logger.Log(nameof(ClientMessageRegistrator), "Client messages unregister");
        }

        public void Dispose()
        {
            _disposable?.Dispose();
        }
    }
}