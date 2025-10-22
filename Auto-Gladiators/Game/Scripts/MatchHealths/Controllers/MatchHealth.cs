using Auto_Gladiators.Game.Scripts.Players;
using Auto_Gladiators.Game.Scripts.ResourceSystem.Contracts;
using UniRx;

namespace Auto_Gladiators.Game.Scripts.MatchHealths
{
    public class MatchHealth : WritableIntChangeable<PlayerDataMsg>, IMatchHealth
    {
        public IReadOnlyReactiveProperty<int> PlayerHealth => InternalValue;
        
        public MatchHealth(int initValue) : base(initValue)
        {
            
        }

        protected override void WriteDataInternal(PlayerDataMsg data)
        {
            data.MatchHealth = PlayerHealth.Value;
        }
    }
}