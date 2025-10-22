using Auto_Gladiators.Game.Scripts.Characters;
using Auto_Gladiators.Game.Scripts.ResourceSystem.Contracts;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    public abstract class Stat : WritableFloatChangeable<CharacterDataMsg>, IStat
    {
        public abstract EStat StatType { get; }
        
        protected Stat(float initValue) : base(initValue)
        {
            
        }

        protected override void WriteDataInternal(CharacterDataMsg data)
        {
            data.Stats.Add(new StatData()
            {
                Stat = StatType,
                Value = InternalValue.Value
            });
        }
    }
}