using System;
using System.Collections.Generic;
using System.Linq;
using Auto_Gladiators.Game.Scripts.Characters;
using Modules.Storages;
using UniRx;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    public class StatsStorage : Storage<EStat, IStat>, IStatsStorage
    {
        private readonly Dictionary<Type, EStat> _typedStats;

        public StatsStorage(List<IStat> stats)
        {
            ItemsInternal = new ReactiveDictionary<EStat, IStat>(stats.ToDictionary(x => x.StatType, v => v));
            _typedStats = Items.ToDictionary(x => x.Value.GetType(), v => v.Key);
        }

        public void Adjust(EStat key, float value)
        {
            if (ItemsInternal.TryGetValue(key, out IStat stat))
            {
                stat.Adjust(value);
            }
        }
        
        public void Set(EStat key, float value)
        {
            if (ItemsInternal.TryGetValue(key, out IStat stat))
            {
                stat.Set(value);
            }
        }

        public void Spend(EStat key, float value)
        {
            if (ItemsInternal.TryGetValue(key, out IStat stat))
            {
                stat.Spend(value);
            }
        }

        public void AddStat(IStat stat)
        {
            ItemsInternal.TryAdd(stat.StatType, stat);
            _typedStats.TryAdd(stat.GetType(), stat.StatType);
        }

        public void RemoveStat(IStat stat)
        {
            ItemsInternal.Remove(stat.StatType);
            _typedStats.Remove(stat.GetType());
        }

        public void RemoveStat(EStat stat)
        {
            if (ItemsInternal.Remove(stat, out IStat removed))
            {
                _typedStats.Remove(removed.GetType());
            }
        }
        
        public T GetStat<T>(EStat statType) where T : IStat
        {
            if (ItemsInternal.TryGetValue(statType, out IStat stat) && stat is T target)
            {
                return target;
            }
            throw new KeyNotFoundException($"");
        }

        public T GetStat<T>() where T : IStat
        {
            if (_typedStats.TryGetValue(typeof(T), out EStat stat) && ItemsInternal[stat] is T target)
            {
                return target;
            }
            throw new ArgumentException("");
        }

        public void WriteData(CharacterDataMsg data)
        {
            data.Stats = new List<StatData>();
            foreach (var stat in ItemsInternal.Values)
            {
                stat.WriteData(data);
            }
        }
    }
}