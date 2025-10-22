using Auto_Gladiators.Game.Scripts.Cards.Attack;

namespace Auto_Gladiators.Game.Scripts.Cards.Behaviours.Attack
{
    public class AttackDamageCard : AttackCard
    {
        public AttackDamageCard(CardInfo cardInfo, int initialLevel = 1) : base(cardInfo, initialLevel)
        {
            
        }

        protected override void OnLevelUp()
        {
            throw new System.NotImplementedException();
        }
    }
}