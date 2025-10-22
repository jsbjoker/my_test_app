using Zenject;

namespace Modules.SceneManagement
{
    public class SceneManagerMonoInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<ZenjectSceneManager>().AsSingle();
        }
    }
}