using Zenject;

namespace Auto_Gladiators.Game.Scripts.DebugContainers
{
    public class GameContainersInstaller : Installer<GameContainersInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<GameConnectionDebugContainer>().AsSingle();
            Container.BindInterfacesTo<GamePlayerInfoDebugContainer>().AsSingle();
        }
    }
}

