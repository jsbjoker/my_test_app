using System.Collections.Generic;
using System.Linq;
using Auto_Gladiators.Game.Scripts.Styles;
using Modules.Entities;

namespace Auto_Gladiators.Game.Scripts.Cards
{
    public class CardsStorage : EntityContainer<ICard>, ICardsStorage
    {
        private readonly ICardProvider _cardProvider;

        public IEnumerable<ICard> Cards => Components.Values;

        public bool ContainCard<T>() where T : ICard => TryGetEntity(out T _);

        public T GetCard<T>() where T : ICard => GetEntity<T>();

        public IEnumerable<ICard> GetCardsByStyle(EStyle style)
        {
            return Components.Values.Where(x => x.Style == style);
        }

        public CardsStorage(ICardProvider cardProvider)
        {
            _cardProvider = cardProvider;
        }

        public void AddCard<T>() where T : ICard
        {
            if (TryGetEntity(out T targetCard))
            {
                targetCard.Merge();
            }
            else
            {
                AddEntity(_cardProvider.GetCard<T>());
            }
        }

        public void RemoveCard<T>() where T : ICard
        {
            RemoveEntity<T>();
        }
    }
}