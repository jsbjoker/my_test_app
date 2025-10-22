using Modules.Networking;
using UnityEngine;
using Zenject;

namespace Auto_Gladiators.Common.Scripts.Networking
{ 
    public class MirrorNetworkInstaller : MonoInstaller
    {
        [SerializeField] private NetworkManagerCallbackProvider _networking;

        public override void InstallBindings()
        {
            Container.Bind<IClientNetworking>().To<ClientMirrorNetworking>().AsSingle().WithArguments(_networking);
            Container.Bind<IServerNetworking>().To<ServerMirrorNetworking>().AsSingle().WithArguments(_networking);
            Container.BindInterfacesTo<NetworkManagerCallbackProvider>().AsSingle();

            Container.Bind<INetworkingFacade>().To<NetworkingFacade>().AsSingle();
            Container.BindInterfacesTo<ServerConnectionStorage>().AsSingle().WithArguments(_networking);
        }

        private void OnValidate()
        {
            _networking ??= GetComponent<NetworkManagerCallbackProvider>();
        }
    }
}