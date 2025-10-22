using UniRx;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    public class Health : Stat
    {
        private readonly ReactiveProperty<bool> _isAlive;

        public IReadOnlyReactiveProperty<bool> IsAlive => _isAlive;
        public IReadOnlyReactiveProperty<float> HealthPoints => InternalValue;
        
        public override EStat StatType => EStat.Health;

        public Health(float initValue) : base(initValue)
        {
            _isAlive = new ReactiveProperty<bool>(initValue > 0);
        }

        public override void Spend(float value)
        {
            base.Spend(value);
            _isAlive.Value = InternalValue.Value > 0f;
        }
    }
}