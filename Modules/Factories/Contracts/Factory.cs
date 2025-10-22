using System.Collections.Generic;
using System.Linq;

namespace Modules.Factories
{
    public abstract class Factory<T, TK> : IFactory<T, TK>
    {
        private readonly List<ISubFactory<T, TK>> _subFactories;

        protected Factory(List<ISubFactory<T, TK>> subFactories)
        {
            _subFactories = subFactories.OrderBy(x => x.BuildOrder).ToList();
        }
        
        public T Create(TK context)
        {
            var instance = CreateInstance(context);
            _subFactories.ForEach(x => x.Build(instance, context));
            AfterCreate(instance);
            return instance;
        }

        protected abstract T CreateInstance(TK context);

        protected virtual void AfterCreate(T instance)
        {
            
        }
    }
}