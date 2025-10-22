using Auto_Gladiators.Game.Scripts.Characters;
using Modules.Factories;
using UnityEngine;
using Zenject;

namespace Auto_Gladiators.Game.Scripts.Stats.Installers
{
    public class ServerStatsInstaller : MonoInstaller
    {
        [SerializeField] private StatRoster _roster;

        public override void InstallBindings()
        {
            Container.Bind<ISubFactory<ICharacter, ECharacter>>().To<ServerStatsSubFactory>().AsSingle().WithArguments(_roster);
        }
    }
}