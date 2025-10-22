using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;

namespace Auto_Gladiators.Game.Scripts.Economies
{
    public class ServerPlayerEconomyFactory : ISubFactory<IPlayer, PlayerServerCreationContext>
    {
        private readonly EconomySettings _economySettings;
        public int BuildOrder => 2;

        public ServerPlayerEconomyFactory(EconomySettings economySettings)
        {
            _economySettings = economySettings;
        }

        public void Build(IPlayer player, PlayerServerCreationContext context)
        {
            player.AddEntity<IPlayerEconomy>(new PlayerEconomy(_economySettings.InitialBalance));
        }
    }
}