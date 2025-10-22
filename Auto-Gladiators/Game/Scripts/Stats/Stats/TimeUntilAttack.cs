using UniRx;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    public class TimeUntilAttack : Stat
    {
        public override EStat StatType => EStat.TimeUntilAttack;

        public IReadOnlyReactiveProperty<float> UntilAttack => InternalValue;
        
        public TimeUntilAttack(float initValue) : base(initValue)
        {
        }
    }
}