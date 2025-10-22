using System;
using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;

namespace Auto_Gladiators.Game.Scripts.Economies
{
    public class ClientPlayerEconomyFactory : ISubFactory<IPlayer, PlayerDataMsg>
    {
        public int BuildOrder => 2;
        
        public void Build(IPlayer player, PlayerDataMsg context)
        {
            if (context.PlayerEconomy.HasValue)
            {
                player.AddEntity(new PlayerEconomy(context.PlayerEconomy.Value));
            }
            else
            {
                throw new ArgumentNullException(nameof(context.PlayerEconomy));
            }
        }
    }
}