using System;
using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;
using Modules.Loggers;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public class MatchEntityFactory : ISubFactory<IPlayer, PlayerServerCreationContext>
    {
        private readonly ILogger _logger;
        public int BuildOrder => 2;

        public MatchEntityFactory(ILogger logger)
        {
            _logger = logger;
        }
        
        public void Build(IPlayer player, PlayerServerCreationContext context)
        {
            if (player.TryGetEntity(out IServerConnection component))
            {
                player.AddEntity<IMatchStateEntity>(new MatchStateEntity(component));
            }
            else
            {
                _logger.LogException(new ArgumentNullException("Cannot find IServerConnection component on player!"));
            }
        }
    }
}