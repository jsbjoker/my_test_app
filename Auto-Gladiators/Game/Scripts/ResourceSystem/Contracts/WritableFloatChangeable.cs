using Modules.DataBuilder;

namespace Auto_Gladiators.Game.Scripts.ResourceSystem.Contracts
{
    public abstract class WritableFloatChangeable<TData> : FloatChangeable, IDataWriter<TData>
    {
        private bool _isChanged = true;

        protected WritableFloatChangeable(float initValue) : base(initValue)
        {
        }

        public sealed override void Adjust(float value)
        {
            base.Adjust(value);
            _isChanged = true;
        }

        public override void Spend(float value)
        {
            base.Spend(value);
            _isChanged = true;
        }

        public void WriteData(TData data)
        {
            if (!_isChanged) return;
            _isChanged = true;
            WriteDataInternal(data);
        }

        protected abstract void WriteDataInternal(TData data);
    }
}