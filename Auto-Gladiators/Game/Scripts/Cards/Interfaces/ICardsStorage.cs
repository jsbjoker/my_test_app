using System.Collections.Generic;
using Auto_Gladiators.Game.Scripts.Styles;

namespace Auto_Gladiators.Game.Scripts.Cards
{
    public interface ICardsStorage
    {
        IEnumerable<ICard> Cards { get; }
        bool ContainCard<T>() where T : ICard;
        T GetCard<T>() where T : ICard;
        IEnumerable<ICard> GetCardsByStyle(EStyle style);
        void AddCard<T>() where T : ICard;
        void RemoveCard<T>() where T : ICard;
    }
}