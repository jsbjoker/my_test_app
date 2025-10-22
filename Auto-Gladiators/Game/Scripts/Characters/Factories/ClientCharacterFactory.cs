using System;
using System.Collections.Generic;
using Auto_Gladiators.Game.Scripts.Players;
using Modules.Factories;

namespace Auto_Gladiators.Game.Scripts.Characters
{
    public class ClientCharacterFactory : Factory<ICharacter, CharacterDataMsg>, ISubFactory<IPlayer, PlayerDataMsg>
    {
        public int BuildOrder => 2;
        
        
        public ClientCharacterFactory(List<ISubFactory<ICharacter, CharacterDataMsg>> subFactories) : base(subFactories)
        {
            
        }
        
        public void Build(IPlayer player, PlayerDataMsg context)
        {
            player.AddEntity(Create(context.CharacterData));
        }

        protected override ICharacter CreateInstance(CharacterDataMsg context)
        {
            if (context.CharacterType.HasValue)
            {
                return new Character((ECharacter)context.CharacterType);
            }
            else
            {
                throw new ArgumentNullException(nameof(context.CharacterType));
            }
        }
    }
}