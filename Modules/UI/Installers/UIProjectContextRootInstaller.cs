using UnityEngine;
using Zenject;

namespace Modules.UI
{ 
    public class UIProjectContextRootInstaller : MonoInstaller
    {
        [SerializeField] private UIProjectContextRoot _projectContextRoot;
        
        public override void InstallBindings()
        {
            Container.Bind<UIProjectContextRoot>().FromInstance(_projectContextRoot).AsSingle();
        }
    }
}