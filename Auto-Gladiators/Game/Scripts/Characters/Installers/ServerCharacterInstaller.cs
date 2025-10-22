using Zenject;

namespace Auto_Gladiators.Game.Scripts.Characters
{
    public class ServerCharacterInstaller : Installer<ServerCharacterInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<Modules.Factories.IFactory<ICharacter, ECharacter>>().To<ServerCharacterFactory>().AsSingle();
            Container.BindInterfacesTo<MatchCharactersProvider>().AsSingle();
        }
    }
}