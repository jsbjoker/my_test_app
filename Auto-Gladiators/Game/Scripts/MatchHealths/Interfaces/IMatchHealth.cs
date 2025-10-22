using Auto_Gladiators.Game.Scripts.Players;
using Auto_Gladiators.Game.Scripts.ResourceSystem;
using Modules.DataBuilder;
using Modules.Entities;
using UniRx;

namespace Auto_Gladiators.Game.Scripts.MatchHealths
{
    public interface IMatchHealth : IDataWriter<PlayerDataMsg>, IChangeable<int>, IEntity
    {
        IReadOnlyReactiveProperty<int> PlayerHealth { get; }
    }
}