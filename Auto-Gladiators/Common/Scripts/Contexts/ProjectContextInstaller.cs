using Auto_Gladiators.Common.Scripts.Authentications;
using Auto_Gladiators.Common.Scripts.GameStateMachine.Installers;
using Auto_Gladiators.Common.Scripts.MessageRegistrars;
using Modules.Contexts;
using Modules.Loggers;
using Modules.SceneManagement;

namespace Auto_Gladiators.Common.Scripts.Contexts
{
    public class ProjectContextInstaller : ContextInstaller
    {
        protected override void InstallContext()
        {
            GameStateMachineInstaller.Install(Container);
            AuthInstaller.Install(Container);
            LoggerInstaller.Install(Container);
            SceneManagerInstaller.Install(Container);
            MessageRegistratorInstaller.Install(Container);
        }
    }
}