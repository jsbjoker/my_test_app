using Zenject;

namespace Auto_Gladiators.Game.Scripts.FakeConnections.Installers
{
    public class FakeConnectionInstaller : Installer<FakeConnectionInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<SelectCharacterMock>().AsTransient();
            Container.Bind<StateMessageMock>().AsTransient();
            
            Container.BindInterfacesTo<FakeConnectionFactory>().AsSingle();
        }
    }
}