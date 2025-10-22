using Auto_Gladiators.Game.Scripts.Players;
using Auto_Gladiators.Game.Scripts.ResourceSystem.Contracts;
using UniRx;

namespace Auto_Gladiators.Game.Scripts.Economies
{
    public class PlayerEconomy : WritableIntChangeable<PlayerDataMsg>, IPlayerEconomy
    {
        public IReadOnlyReactiveProperty<int> Balance => InternalValue;
        
        public PlayerEconomy(int initValue) : base(initValue)
        {
            
        }

        protected override void WriteDataInternal(PlayerDataMsg data)
        {
            data.PlayerEconomy = Balance.Value;
        }
    }
}