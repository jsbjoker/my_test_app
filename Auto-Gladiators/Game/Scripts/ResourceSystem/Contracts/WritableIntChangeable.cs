using Modules.DataBuilder;

namespace Auto_Gladiators.Game.Scripts.ResourceSystem.Contracts
{
    public abstract class WritableIntChangeable<TData> : IntChangeable, IDataWriter<TData>
    {
        private bool _isChanged = true;

        protected WritableIntChangeable(int initValue) : base(initValue)
        {
        }

        public override void Adjust(int value)
        {
            base.Adjust(value);
            _isChanged = true;
        }

        public override void Spend(int value)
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