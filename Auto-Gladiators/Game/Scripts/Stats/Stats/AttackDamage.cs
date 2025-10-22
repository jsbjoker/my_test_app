using UniRx;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    public class AttackDamage : Stat
    {
        public IReadOnlyReactiveProperty<float> Damage => InternalValue;
        
        public override EStat StatType => EStat.AttackDamage;
        
        public AttackDamage(float initValue) : base(initValue)
        {
        }
    }
}