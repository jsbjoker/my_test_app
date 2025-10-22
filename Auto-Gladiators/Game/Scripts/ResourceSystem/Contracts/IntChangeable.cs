using UniRx;

namespace Auto_Gladiators.Game.Scripts.ResourceSystem.Contracts
{
    public class IntChangeable : IChangeable<int>
    {
        protected readonly ReactiveProperty<int> InternalValue;

        public IntChangeable(int initValue)
        {
            InternalValue = new IntReactiveProperty(initValue);
        }

        public virtual void Adjust(int value)
        {
            InternalValue.Value += value;
        }

        public virtual void Spend(int value)
        {
            InternalValue.Value = InternalValue.Value - value > 0 ? InternalValue.Value - value : 0;
        }

        public void Set(int value)
        {
            InternalValue.Value  = value;
        }
    }
}