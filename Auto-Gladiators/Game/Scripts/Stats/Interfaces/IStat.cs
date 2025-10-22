using Auto_Gladiators.Game.Scripts.Characters;
using Auto_Gladiators.Game.Scripts.ResourceSystem;
using Modules.DataBuilder;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    public interface IStat : IChangeable<float>, IDataWriter<CharacterDataMsg>
    {
        EStat StatType { get; }
    }
}