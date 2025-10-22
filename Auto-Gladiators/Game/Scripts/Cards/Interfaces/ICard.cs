using Auto_Gladiators.Game.Scripts.Styles;
using Modules.Entities;

namespace Auto_Gladiators.Game.Scripts.Cards
{
    public interface ICard : IEntity
    {
        EStyle Style { get; }
        int Level { get; }
        bool CanMerge { get; }
        void Merge();
    }
}