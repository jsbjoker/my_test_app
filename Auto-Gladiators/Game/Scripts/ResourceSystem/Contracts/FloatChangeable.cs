using UniRx;

namespace Auto_Gladiators.Game.Scripts.ResourceSystem.Contracts
{
    public class FloatChangeable : IChangeable<float>
    {
        protected readonly ReactiveProperty<float> InternalValue;

        protected FloatChangeable(float initValue)
        {
            InternalValue = new FloatReactiveProperty(initValue);
        }

        public virtual void Adjust(float value)
        {
            InternalValue.Value += value;
        }

        public virtual void Spend(float value)
        {
            InternalValue.Value = InternalValue.Value - value > 0f ? InternalValue.Value - value : 0f;
        }

        public void Set(float value)
        {
            InternalValue.Value = value;
        }
    }
}