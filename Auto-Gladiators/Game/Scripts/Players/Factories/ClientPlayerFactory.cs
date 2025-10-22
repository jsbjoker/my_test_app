using System.Collections.Generic;
using Modules.Factories;

namespace Auto_Gladiators.Game.Scripts.Players
{
    public class ClientPlayerFactory : Factory<IPlayer, PlayerDataMsg>
    {
        private readonly IClientPlayerStorage _playerStorage;

        public ClientPlayerFactory(List<ISubFactory<IPlayer, PlayerDataMsg>> subFactories,
            IClientPlayerStorage playerStorage) : base(subFactories)
        {
            _playerStorage = playerStorage;
        }

        protected override IPlayer CreateInstance(PlayerDataMsg context)
        {
            return new Player(context.PlayerId);
        }

        protected override void AfterCreate(IPlayer instance)
        {
            _playerStorage.Add(instance.PlayerId, instance);
        }
    }
}