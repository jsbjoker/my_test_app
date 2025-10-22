using Auto_Gladiators.Game.Scripts.Characters;
using Modules.Entities;
using UnityEngine;

namespace Auto_Gladiators.Game.Scripts.CharacterAnimations
{
    public class AnimatorEntityView : SerializedEntity, ICharacterEntity
    {
        [SerializeField] private Animator _animator;

        public Animator Animator => _animator;
    }
}