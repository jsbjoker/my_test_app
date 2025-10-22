using Modules.Networking;

namespace Modules.DataBuilder
{
    public interface IDataBuilder<out TResult> where TResult : struct, INetworkMessage
    {
        TResult BuildData();
    }
}