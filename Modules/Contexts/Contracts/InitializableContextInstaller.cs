namespace Modules.Contexts
{
    public abstract class InitializableContextInstaller : ContextInstaller
    {
        public override void InstallBindings()
        {
            base.InstallBindings();
            Container.Bind<ContextInitializer>().AsSingle();
        }
    }
}