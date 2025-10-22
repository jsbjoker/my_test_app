using System.Collections.Generic;
using Modules.Factories;

namespace Auto_Gladiators.Game.Scripts.Players
{
    public class ServerPlayerFactory : Factory<IPlayer, PlayerServerCreationContext>
    {
        private readonly IServerPlayerStorage _serverPlayerStorage;

        public ServerPlayerFactory(List<ISubFactory<IPlayer, PlayerServerCreationContext>> subFactories, IServerPlayerStorage serverPlayerStorage) : base(subFactories)
        {
            _serverPlayerStorage = serverPlayerStorage;
        }

        protected override IPlayer CreateInstance(PlayerServerCreationContext context)
        {
            var player = new Player(context.PlayerId);
            return player;
        }

        protected override void AfterCreate(IPlayer instance)
        {
            _serverPlayerStorage.Add(instance.PlayerId, instance);
        }
    }
}