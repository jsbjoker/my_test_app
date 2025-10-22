using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;

namespace Auto_Gladiators.Game.Scripts.MatchHealths
{
    public class ServerMatchHealthFactory : ISubFactory<IPlayer, PlayerServerCreationContext>
    {
        private readonly MatchHealthSettings _settings;
        
        public int BuildOrder => 2;

        public ServerMatchHealthFactory(MatchHealthSettings settings)
        {
            _settings = settings;
        }

        public void Build(IPlayer player, PlayerServerCreationContext _)
        {
            player.AddEntity<IMatchHealth>(new MatchHealth(_settings.MatchHealth));
        }
    }
}