using UniRx;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    public class AttackSpeed : Stat
    {
        public IReadOnlyReactiveProperty<float> Speed => InternalValue;
        
        public override EStat StatType => EStat.AttackSpeed;
        
        public AttackSpeed(float initValue) : base(initValue)
        {
        }
    }
}