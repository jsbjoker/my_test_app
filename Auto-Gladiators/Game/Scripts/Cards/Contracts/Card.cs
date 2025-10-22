using System;
using Auto_Gladiators.Game.Scripts.Styles;

namespace Auto_Gladiators.Game.Scripts.Cards
{
    public abstract class Card : ICard
    {
        private readonly CardInfo _cardInfo;
        private int _level;
        
        public abstract EStyle Style { get; }
        
        public int Level => _level;
        public int MaxLevel => _cardInfo.MaxLevel;
        
        public bool CanMerge => Level < MaxLevel;

        protected Card(CardInfo cardInfo, int initialLevel = 1)
        {
            _cardInfo = cardInfo;
            _level = initialLevel;
        }
        
        public void Merge()
        {
            _level = Math.Clamp(_level + 1, 0, MaxLevel);
            OnLevelUp();
        }

        protected abstract void OnLevelUp();
    }
}