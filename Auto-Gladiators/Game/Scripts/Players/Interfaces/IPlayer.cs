using Modules.DataBuilder;
using Modules.Entities;

namespace Auto_Gladiators.Game.Scripts.Players
{
    public interface IPlayer : IEntityContainer<IEntity>, IDataBuilder<PlayerDataMsg>
    {
        string PlayerId { get; }
    }
}