using System.Threading;
using Auto_Gladiators.Game.Scripts.Characters;
using Cysharp.Threading.Tasks;

namespace Auto_Gladiators.Game.Scripts.CharacterAnimations
{
    public class CharacterAnimatorInitializer
    {
        public UniTask InitializeAsync(ICharacter character, CancellationToken token = default)
        {
            var animator = new CharacterAnimator(character.GetEntity<AnimatorEntityView>());
            character.AddEntity(animator);
            return UniTask.CompletedTask;
        }

        public void Initialize(ICharacter character)
        {
            var animator = new CharacterAnimator(character.GetEntity<AnimatorEntityView>());
            character.AddEntity(animator);
        }
    }
}