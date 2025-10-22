using Auto_Gladiators.Game.Scripts.Players;
using Auto_Gladiators.Game.Scripts.ResourceSystem;
using Modules.DataBuilder;
using Modules.Entities;
using UniRx;

namespace Auto_Gladiators.Game.Scripts.Economies
{
    public interface IPlayerEconomy : IChangeable<int>, IDataWriter<PlayerDataMsg>, IEntity
    {
        public IReadOnlyReactiveProperty<int> Balance { get; }
    }
}