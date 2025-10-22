using Auto_Gladiators.Common.Scripts.Authentications;
using Modules.Storages;

namespace Auto_Gladiators.Game.Scripts.Players
{
    public class ClientPlayerStorage : Storage<string, IPlayer>, IClientPlayerStorage
    {
        private readonly IAuth _auth;
        
        public IPlayer Local => Items[_auth.PlayerId];

        public ClientPlayerStorage(IAuth auth)
        {
            _auth = auth;
        }
    }
}