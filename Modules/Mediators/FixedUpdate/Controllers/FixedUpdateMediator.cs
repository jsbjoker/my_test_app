using System.Collections.Generic;
using Modules.Collections.SafeList;
using UnityEngine;
using Zenject;

namespace Modules.Mediators.FixedUpdate
{
    public class FixedUpdateMediator : IFixedTickable, IFixedUpdateMediator
    {
        private readonly ISafeList<IFixedUpdatable> _fixedUpdatables;
        
        public FixedUpdateMediator(List<IFixedUpdatable> fixedUpdatables)
        {
            _fixedUpdatables = new SafeList<IFixedUpdatable>(fixedUpdatables);
        }

        public void AddFixedUpdatable(IFixedUpdatable fixedUpdatable)
        {
            _fixedUpdatables.Add(fixedUpdatable);
        }

        public void RemoveFixedUpdatable(IFixedUpdatable fixedUpdatable)
        {
            _fixedUpdatables.Remove(fixedUpdatable);
        }
        
        public void FixedTick()
        {
            _fixedUpdatables.ApplyPending();
            foreach (var fixedUpdatable in _fixedUpdatables)
            {
                fixedUpdatable.FixedUpdate(Time.fixedDeltaTime);
            }
        }
    }
}