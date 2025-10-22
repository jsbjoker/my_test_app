using Zenject;

namespace Auto_Gladiators.Game.Scripts.DebugContainers
{
    public class ServerContainerInstaller : Installer<ServerContainerInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<GameEmptyPlayerSpawnerDebugContainer>().AsSingle();
        }
    }
}