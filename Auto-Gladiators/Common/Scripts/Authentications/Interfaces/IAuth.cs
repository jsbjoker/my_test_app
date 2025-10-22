using System.Threading;
using Cysharp.Threading.Tasks;

namespace Auto_Gladiators.Common.Scripts.Authentications
{
    public interface IAuth
    {
        public string PlayerId { get; }
        UniTask<string> Login(CancellationToken token = default);
    }
}