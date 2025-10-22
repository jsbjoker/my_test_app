using System.Linq;
using Modules.DataBuilder;
using Modules.Entities;

namespace Auto_Gladiators.Game.Scripts.Players
{
    public sealed class Player : EntityContainer<IEntity>, IPlayer
    {
        public string PlayerId { get; }
        
        public Player(string playerId)
        {
            PlayerId = playerId;
        }

        public PlayerDataMsg BuildData()
        {
            PlayerDataMsg playerData = default;
            playerData.PlayerId = PlayerId;
            foreach (var writableEntity in Components.Values.OfType<IDataWriter<PlayerDataMsg>>())
            {
                writableEntity.WriteData(playerData);
            }
            return playerData;
        }
    }
}