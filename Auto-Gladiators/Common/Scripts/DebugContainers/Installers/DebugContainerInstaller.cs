using Zenject;

namespace Auto_Gladiators.Common.Scripts.DebugContainers
{
    public class DebugContainerInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<SRDebuggerContainerController>().AsSingle();
            Container.BindInterfacesTo<ConnectionStateContainer>().AsSingle();
        }
    }
}