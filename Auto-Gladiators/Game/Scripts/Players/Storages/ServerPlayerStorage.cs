using System.Linq;
using Modules.Networking;
using Modules.Storages;

namespace Auto_Gladiators.Game.Scripts.Players
{
    public sealed class ServerPlayerStorage : Storage<string, IPlayer>, IServerPlayerStorage
    {
        public void Remove(int connectionId)
        {
            var playerId = Items.First(x => x.Value.GetEntity<IServerConnection>().ConnId == connectionId).Key;
            Remove(playerId);
        }
    }
}