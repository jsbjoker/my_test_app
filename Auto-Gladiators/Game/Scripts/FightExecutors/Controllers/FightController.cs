using System.Collections.Generic;
using System.Linq;

namespace Auto_Gladiators.Game.Scripts.FightExecutors
{
    public class FightController
    {
        private List<IFightExecutor> _executors;
        private List<Opponents> _opponents = new();
        
        public FightController(List<IFightExecutor> executors)
        {
            _executors = executors.OrderBy(x => x.ExecutionOrder).ToList();
        }

        public void ProcessFight()
        {
            foreach (var opponent in _opponents)
            {
                foreach (var fightExecutor in _executors)
                {
                    fightExecutor.Execute(opponent.Opponent1, opponent.Opponent2);
                    fightExecutor.Execute(opponent.Opponent2, opponent.Opponent1);
                }
            }
        }
    }
}