using Auto_Gladiators.Game.Scripts.Characters;
using Auto_Gladiators.Game.Scripts.ResourceSystem;
using Modules.DataBuilder;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    public interface IStatsStorage : ICharacterEntity, IKeyChangeable<EStat, float>, IDataWriter<CharacterDataMsg>
    {
        T GetStat<T>() where T : IStat;
        T GetStat<T>(EStat stat) where T : IStat;
        void AddStat(IStat stat);
        void RemoveStat(IStat stat);
        void RemoveStat(EStat stat);
    }
}