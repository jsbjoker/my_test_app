using Auto_Gladiators.Game.Scripts.Players;

namespace Auto_Gladiators.Game.Scripts.FightExecutors.Executors
{
    public class AttackCooldownExecutor : IFightExecutor
    {
        public int ExecutionOrder => 0;
        
        public void Execute(IPlayer from, IPlayer to)
        {
            throw new System.NotImplementedException();
        }
    }
}