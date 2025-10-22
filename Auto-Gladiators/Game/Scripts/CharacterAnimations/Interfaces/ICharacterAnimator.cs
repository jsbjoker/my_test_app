using Auto_Gladiators.Game.Scripts.Characters;

namespace Auto_Gladiators.Game.Scripts.CharacterAnimations
{
    public interface ICharacterAnimator : ICharacterEntity
    {
        void SetBool(ECharacterAnimation anim, bool value);
    }
}