using System.Collections.Generic;
using Modules.Networking;

namespace Modules.DataBuilder
{
    public abstract class DataBuilder<TResult> : IDataBuilder<TResult> where TResult : struct, INetworkMessage
    {
        private readonly List<IDataWriter<TResult>> _writers;

        protected DataBuilder(List<IDataWriter<TResult>> writers)
        {
            _writers = writers;
        }

        public TResult BuildData()
        {
            TResult instance = default;
            foreach (var writer in _writers)
            {
                writer.WriteData(instance);
            }
            return instance;
        }
    }
}