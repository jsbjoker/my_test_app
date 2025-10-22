using System.Collections.Generic;
using Modules.Networking;
using Zenject;

namespace Auto_Gladiators.Game.Scripts.FakeConnections
{
    public class FakeConnectionFactory : IFakeConnectionFactory
    {
        private readonly DiContainer _container;

        public FakeConnectionFactory(DiContainer container)
        {
            _container = container;
        }


        public IServerConnection CreateFakeConnection()
        {
            var mocs = new List<IAnswerMock>()
            {
                _container.Instantiate<StateMessageMock>(),
                _container.Instantiate<SelectCharacterMock>()
            };
            return new FakeConnection(mocs);
        }
    }
}