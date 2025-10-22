namespace Auto_Gladiators.Game.Scripts.Characters
{
    public class MatchCharactersProvider : IMatchCharactersProvider
    {
        public ECharacter[] GetMatchCharacters()
        {
            return new[]
            {
                ECharacter.Character1,
                ECharacter.Character2,
                ECharacter.Character3
            };
        }
    }
}