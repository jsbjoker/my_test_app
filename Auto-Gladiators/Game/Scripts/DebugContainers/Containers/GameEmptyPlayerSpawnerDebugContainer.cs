using System;
using System.ComponentModel;
using Auto_Gladiators.Common.Scripts.DebugContainers;
using Auto_Gladiators.Game.Scripts.Players;
using JetBrains.Annotations;
using Modules.Factories;
using Modules.Networking.Server;
using SRDebugger;

namespace Auto_Gladiators.Game.Scripts.DebugContainers
{
    public class GameEmptyPlayerSpawnerDebugContainer : DebugContainerBase
    {
        private readonly IFactory<IPlayer, PlayerServerCreationContext> _playerFactory;

        public GameEmptyPlayerSpawnerDebugContainer(IFactory<IPlayer, PlayerServerCreationContext> playerFactory)
        {
            _playerFactory = playerFactory;
        }
        
        [TabName("Options")]
        [Category("Spawner")]
        [DisplayName(nameof(SpawnEmptyPlayer))]
        [UsedImplicitly]
        public void SpawnEmptyPlayer()
        {
            var fakeId = "empty_player_" + Guid.NewGuid();
            _playerFactory.Create(new PlayerServerCreationContext(fakeId, new EmptyServerConnection()));
        }
    }
}