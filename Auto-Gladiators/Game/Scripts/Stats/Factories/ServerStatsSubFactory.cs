using System.Linq;
using Auto_Gladiators.Game.Scripts.Characters;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    public class ServerStatsSubFactory : StatsSubFactory<ICharacter, ECharacter>
    {
        private readonly StatRoster _roster;

        public ServerStatsSubFactory(StatRoster roster)
        {
            _roster = roster;
        }

        public override void Build(ICharacter character, ECharacter characterType)
        {
            var values = _roster.Stats[characterType];
            var stats = values.Select(x => StatsFactories[x.Key].Invoke(x.Value));
            var storage = new StatsStorage(stats.ToList());
            character.AddEntity<IStatsStorage>(storage);
        }
    }
}