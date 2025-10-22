using Zenject;

namespace Modules.SceneManagement
{
    public class SceneManagerInstaller : Installer<SceneManagerInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<ZenjectSceneManager>().AsSingle();
        }
    }
}