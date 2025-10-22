using Auto_Gladiators.Game.Scripts.Characters;
using Modules.Factories;
using Zenject;

namespace Auto_Gladiators.Game.Scripts.Stats.Installers
{
    public class ClientStatsInstaller : Installer<ClientStatsInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<ISubFactory<ICharacter, CharacterDataMsg>>().To<ClientStatsSubFactory>().AsSingle();
        }
    }
}