using System;
using System.Threading;
using Auto_Gladiators.Game.Scripts.Characters;
using Auto_Gladiators.Game.Scripts.Players;
using Cysharp.Threading.Tasks;
using Modules.Loggers;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public class ServerSelectCharacterState : ServerMatchState
    {
        private readonly MatchSettings _matchSettings;
        private readonly ILogger _logger;
        private readonly IMatchCharactersProvider _charactersProvider;
        private IServerNetworking _networking;
        
        public override EMatchState State => EMatchState.SelectCharacter;
        
        public ServerSelectCharacterState(IServerPlayerStorage playersStorage, MatchSettings matchSettings,
            ILogger logger, IMatchCharactersProvider charactersProvider) : base(playersStorage)
        {
            _matchSettings = matchSettings;
            _logger = logger;
            _charactersProvider = charactersProvider;
        }

        public override UniTask EnterAsync(CancellationToken token = default)
        {
            StartSelectCharacterProcess(token).Forget();
            return UniTask.CompletedTask;
        }

        private async UniTask StartSelectCharacterProcess(CancellationToken token = default)
        {
            try
            {
                var endSelect = DateTime.Now.AddSeconds(_matchSettings.SelectHeroDuration);
                await SyncAll(new MatchConfigurationMsg(_charactersProvider.GetMatchCharacters(), endSelect, State));
                await UniTask.WaitWhile(() => endSelect > DateTime.Now, cancellationToken: token);
                var results = await UniTask.WhenAll(PlayersStorage.Items.Values.Select(async p =>
                {
                    var response = await p.GetEntity<IServerConnection>().SendAsync<GetSelectsMsg, PlayerSelectMsg>(default);
                    return new SelectPlayerData(p.PlayerId, response.Character);
                }));
                StateMachine.EnterStateAsync<ServerInitMatchState, SelectPlayerData[]>(results).Forget();
            }
            catch (OperationCanceledException)
            {
                //ignored
            }
            catch (Exception ex)
            {
                _logger.LogException(ex);
            }
        }
    }
}