using System;
using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;

namespace Auto_Gladiators.Game.Scripts.MatchHealths
{
    public class ClientMatchHealthFactory : ISubFactory<IPlayer, PlayerDataMsg>
    {
        public int BuildOrder => 2;
        
        public void Build(IPlayer player, PlayerDataMsg context)
        {
            if (context.MatchHealth.HasValue)
            {
                player.AddEntity<IMatchHealth>(new MatchHealth(context.MatchHealth.Value));
            }
            else
            {
                throw new ArgumentNullException(nameof(context.MatchHealth));
            }
        }
    }
}