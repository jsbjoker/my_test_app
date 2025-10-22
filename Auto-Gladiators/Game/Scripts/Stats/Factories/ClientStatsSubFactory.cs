using System.Linq;
using Auto_Gladiators.Game.Scripts.Characters;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    public class ClientStatsSubFactory : StatsSubFactory<ICharacter, CharacterDataMsg>
    {
        public override void Build(ICharacter obj, CharacterDataMsg context)
        {
            var stats = context.Stats.Select(x => StatsFactories[x.Stat].Invoke(x.Value));
            var storage = new StatsStorage(stats.ToList());
            obj.AddEntity<IStatsStorage>(storage);
        }
    }
}