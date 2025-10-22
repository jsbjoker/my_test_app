using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;
using UnityEngine;
using Zenject;

namespace Auto_Gladiators.Game.Scripts.MatchHealths
{
    public class ServerMatchHealthInstaller : MonoInstaller
    {
        [SerializeField] private MatchHealthSettings _settings;
        
        public override void InstallBindings()
        {
            Container.BindInstance(_settings).AsSingle();
            
            Container.Bind<ISubFactory<IPlayer, PlayerServerCreationContext>>().To<ServerMatchHealthFactory>().AsSingle();
        }
    }
}