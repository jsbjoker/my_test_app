using System;
using System.Collections.Generic;
using Modules.Factories;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    public abstract class StatsSubFactory<TObj, TContext> : ISubFactory<TObj, TContext>
    {
        protected readonly Dictionary<EStat, Func<float, IStat>> StatsFactories = new()
        {
            [EStat.AttackDamage] = initValue => new AttackDamage(initValue),
            [EStat.AttackSpeed] = initValue => new AttackSpeed(initValue),
            [EStat.Health] = initValue => new Health(initValue),
            [EStat.MaxHealth] = initValue => new MaxHealth(initValue)
        };

        public int BuildOrder => 0;

        public abstract void Build(TObj obj, TContext context);
    }
}