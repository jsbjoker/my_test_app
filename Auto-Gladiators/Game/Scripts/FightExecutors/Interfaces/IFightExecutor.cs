using Auto_Gladiators.Game.Scripts.Players;

namespace Auto_Gladiators.Game.Scripts.FightExecutors
{
    public interface IFightExecutor
    {
        int ExecutionOrder { get; }
        void Execute(IPlayer from, IPlayer to);
    }
}