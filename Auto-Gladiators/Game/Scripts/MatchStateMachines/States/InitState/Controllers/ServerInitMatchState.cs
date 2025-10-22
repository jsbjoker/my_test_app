using System.Linq;
using System.Threading;
using Auto_Gladiators.Game.Scripts.Characters;
using Auto_Gladiators.Game.Scripts.Players;
using Cysharp.Threading.Tasks;
using Modules.Extensions;
using Modules.Factories;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public class ServerInitMatchState : ServerMatchState
    {
        private readonly IFactory<ICharacter, ECharacter> _characterFactory;
        private readonly IMatchCharactersProvider _charactersProvider;
        public override EMatchState State => EMatchState.BeforeStartInit;
        
        public ServerInitMatchState(IServerPlayerStorage playersStorage, IFactory<ICharacter, ECharacter> characterFactory,
            IMatchCharactersProvider charactersProvider) : base(playersStorage)
        {
            _characterFactory = characterFactory;
            _charactersProvider = charactersProvider;
        }

        public override async UniTask EnterAsync<T>(T data, CancellationToken token = default)
        {
            var selects = GetData<T, SelectPlayerData[]>(data);
            foreach (var selectPlayerData in selects)
            {
                ECharacter character = selectPlayerData.Character.HasValue ? (ECharacter)selectPlayerData.Character.Value : _charactersProvider.GetMatchCharacters().GetRandom();
                PlayersStorage.Items[selectPlayerData.PlayerId].AddEntity(_characterFactory.Create(character));
            }
            var message = new InitStateMsg()
            {
                State = State,
                Players = new MultiplePlayerDataMsg()
                {
                    PlayersInfo = PlayersStorage.Items.Values.Select(x => x.BuildData()).ToArray()
                }
            };
            await SyncAll(message);
        }
    }
}