using System.Collections.Generic;
using UnityEngine;

namespace Auto_Gladiators.Game.Scripts.CharacterAnimations
{
    public class CharacterAnimator : ICharacterAnimator
    {
        private readonly AnimatorEntityView _animatorEntity;

        private readonly Dictionary<ECharacterAnimation, int> _cachedAnimations = new()
        {
            [ECharacterAnimation.Attack] = Animator.StringToHash("Attack"),
            [ECharacterAnimation.Idle] = Animator.StringToHash("Idle")
        };

        private Animator Animator => _animatorEntity.Animator;
        
        public CharacterAnimator(AnimatorEntityView view)
        {
            _animatorEntity = view;
        }
        
        public void SetBool(ECharacterAnimation anim, bool value)
        {
            if (_cachedAnimations.TryGetValue(anim, out var id))
            {
                Animator.SetBool(id, value);
            }
        }
    }
}