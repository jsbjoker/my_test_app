using Auto_Gladiators.Game.Scripts.DebugContainers;
using Auto_Gladiators.Game.Scripts.Economies;
using Auto_Gladiators.Game.Scripts.MatchHealths;
using Auto_Gladiators.Game.Scripts.MatchStateMachines;
using Auto_Gladiators.Game.Scripts.Stats.Installers;
using Modules.Contexts;

namespace Auto_Gladiators.Game.Scripts.Contexts
{
    public class ClientContextInstaller : InitializableContextInstaller
    {
        protected override void InstallContext()
        {
            ClientMatchGsmInstaller.Install(Container);
            GameContainersInstaller.Install(Container);
            ClientStatsInstaller.Install(Container);
            ClientMatchHealthInstaller.Install(Container);
            ClientEconomyInstaller.Install(Container);
        }
    }
}