using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.Players
{
    public class PlayerServerCreationContext
    {
        public string PlayerId { get; }
        public IServerConnection Connection { get; }

        public PlayerServerCreationContext(string playerId, IServerConnection connection)
        {
            PlayerId = playerId;
            Connection = connection;
        }
    }
}