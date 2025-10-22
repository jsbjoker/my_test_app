using Zenject;

namespace Modules.Contexts
{
    public abstract class ContextInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            InjectChildren();
            InstallContext();
        }

        private void InjectChildren()
        {
            var installers = GetComponentsInChildren<MonoInstaller>();
            foreach (var installer in installers)
            {
                if (installer == this) continue;
                Container.Inject(installer);
                installer.InstallBindings();
            }
        }

        protected abstract void InstallContext();
    }
}