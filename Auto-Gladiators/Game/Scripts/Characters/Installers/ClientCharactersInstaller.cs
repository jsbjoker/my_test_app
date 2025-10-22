using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;
using UnityEngine;
using Zenject;

namespace Auto_Gladiators.Game.Scripts.Characters
{
    public class ClientCharactersInstaller : MonoInstaller
    {
        [SerializeField] private CharacterSettings _characterSettings;

        public override void InstallBindings()
        {
            Container.BindInstance(_characterSettings).AsSingle();
            
            Container.Bind(typeof(ISubFactory<IPlayer, PlayerDataMsg>),
                typeof(Modules.Factories.IFactory<ICharacter, CharacterDataMsg>)).To<ClientCharacterFactory>().AsSingle();
        }
    }
}