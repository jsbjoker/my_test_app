using UniRx;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    public class MaxHealth : Stat
    {
		public IReadOnlyReactiveProperty<float> MaxHealthPoints => InternalValue;
        
        public override EStat StatType => EStat.MaxHealth;

        public MaxHealth(float initValue) : base(initValue)
        {
        }
    }
}