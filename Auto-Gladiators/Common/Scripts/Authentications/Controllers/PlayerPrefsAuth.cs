using System.Threading;
using Cysharp.Threading.Tasks;
using Random = System.Random;

namespace Auto_Gladiators.Common.Scripts.Authentications
{
    public class PlayerPrefsAuth : IAuth
    {
        private const string PlayerIdKey = "Player_Id_Auth_Key";
        
        private readonly Random _random = new Random();
        
        public string PlayerId { get; private set; }
        
        public UniTask<string> Login(CancellationToken token = default)
        {
            PlayerId = GetRandomPlayerId();
            return UniTask.FromResult(PlayerId);
        }

        private string GetRandomPlayerId()
        {
            return $"Fake_Player_{_random.Next(0, int.MaxValue)}";
        }
    }
}