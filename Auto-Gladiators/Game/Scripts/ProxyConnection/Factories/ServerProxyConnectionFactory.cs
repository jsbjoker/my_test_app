using Auto_Gladiators.Game.Scripts.FakeConnections;
using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.ProxyConnection
{
    public class ServerProxyConnectionFactory : ISubFactory<IPlayer, PlayerServerCreationContext>
    {
        private readonly IFakeConnectionFactory _fakeConnectionFactory;
        public int BuildOrder => 0;

        public ServerProxyConnectionFactory(IFakeConnectionFactory fakeConnectionFactory)
        {
            _fakeConnectionFactory = fakeConnectionFactory;
        }

        public void Build(IPlayer player, PlayerServerCreationContext context)
        {
            var proxyConnection = new ServerProxyConnection(context.Connection, _fakeConnectionFactory.CreateFakeConnection());
            player.AddEntity<IServerConnection>(proxyConnection);
            player.AddEntity<IServerProxyConnection>(proxyConnection);
        }
    }
}