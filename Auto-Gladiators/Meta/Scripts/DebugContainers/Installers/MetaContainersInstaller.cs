using Zenject;

namespace Auto_Gladiators.Meta.Scripts.DebugContainers
{
    public class MetaContainersInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<MetaConnectionDebugContainer>().AsSingle();
            Container.BindInterfacesTo<MetaPlayerInfoDebugContainer>().AsSingle();
        }
    }
}

