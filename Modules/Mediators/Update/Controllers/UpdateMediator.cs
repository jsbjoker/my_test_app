using System.Collections.Generic;
using Modules.Collections.SafeList;
using UnityEngine;
using Zenject;

namespace Modules.Mediators.Update
{
    public class UpdateMediator : ITickable, IUpdateMediator
    {
        private readonly ISafeList<IUpdatable> _updatables;
        
        public UpdateMediator(List<IUpdatable> updatables)
        {
            _updatables = new SafeList<IUpdatable>(updatables);
        }

        public void AddUpdatable(IUpdatable fixedUpdatable)
        {
            _updatables.Add(fixedUpdatable);
        }

        public void RemoveUpdatable(IUpdatable fixedUpdatable)
        {
            _updatables.Remove(fixedUpdatable);
        }
        
        public void Tick()
        {
            _updatables.ApplyPending();
            foreach (var fixedUpdatable in _updatables)
            {
                fixedUpdatable.FixedUpdate(Time.fixedDeltaTime);
            }
        }
    }
}