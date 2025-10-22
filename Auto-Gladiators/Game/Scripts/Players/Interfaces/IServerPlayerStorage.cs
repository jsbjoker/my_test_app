using Modules.Storages;

namespace Auto_Gladiators.Game.Scripts.Players
{
    public interface IServerPlayerStorage : IStorage<string, IPlayer>
    {
        void Remove(int connectionId);
    }
}