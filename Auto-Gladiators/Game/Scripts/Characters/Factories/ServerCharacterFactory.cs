using System.Collections.Generic;
using Modules.Factories;

namespace Auto_Gladiators.Game.Scripts.Characters
{
    public class ServerCharacterFactory : Factory<ICharacter, ECharacter>
    {
        public ServerCharacterFactory(List<ISubFactory<ICharacter, ECharacter>> subFactories) : base(subFactories)
        {
        }

        protected override ICharacter CreateInstance(ECharacter context)
        {
            return new Character(context);
        }
    }
}