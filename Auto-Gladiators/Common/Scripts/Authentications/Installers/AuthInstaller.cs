using Zenject;

namespace Auto_Gladiators.Common.Scripts.Authentications
{
    public class AuthInstaller : Installer<AuthInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<PlayerPrefsAuth>().AsSingle();
        }
    }
}