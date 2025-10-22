using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using Modules.AssetProviders;
using UnityEngine;

namespace Auto_Gladiators.Game.Scripts.Characters
{
    [CreateAssetMenu(menuName = "Settings/Game/Characters/" + nameof(CharacterSettings), fileName = nameof(CharacterSettings))]
    public class CharacterSettings : ScriptableObject
    {
        [SerializeField] private SerializedDictionary<ECharacter, ESpriteKey> _charactersIcons;

        public IReadOnlyDictionary<ECharacter, ESpriteKey> CharactersIcons => _charactersIcons;
    }
}