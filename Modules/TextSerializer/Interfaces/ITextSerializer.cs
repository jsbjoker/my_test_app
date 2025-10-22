using System.Threading;
using Cysharp.Threading.Tasks;

namespace Modules.TextSerializer
{
    public interface ITextSerializer
    {
        UniTask<string> SerializeAsync(object obj, CancellationToken token = default);
        UniTask<T> DeserializeAsync<T>(string json, CancellationToken token = default);
    }
}

