using Modules.Storages;

namespace Auto_Gladiators.Game.Scripts.Players
{
    public interface IClientPlayerStorage : IStorage<string, IPlayer>
    {
        IPlayer Local { get; }
    }
}