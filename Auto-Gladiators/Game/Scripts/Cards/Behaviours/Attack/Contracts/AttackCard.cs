using Auto_Gladiators.Game.Scripts.Styles;

namespace Auto_Gladiators.Game.Scripts.Cards.Attack
{
    public abstract class AttackCard : Card
    {
        protected AttackCard(CardInfo cardInfo, int initialLevel = 1) : base(cardInfo, initialLevel)
        {
        }

        public override EStyle Style => EStyle.Attack;
    }
}