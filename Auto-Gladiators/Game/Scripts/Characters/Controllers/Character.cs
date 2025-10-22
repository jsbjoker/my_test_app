using System.Linq;
using Auto_Gladiators.Game.Scripts.Players;
using Modules.DataBuilder;
using Modules.Entities;

namespace Auto_Gladiators.Game.Scripts.Characters
{
    public class Character : EntityContainer<ICharacterEntity>, ICharacter
    {
        public ECharacter CharacterType { get; }

        public Character(ECharacter characterType)
        {
            CharacterType = characterType;
        }

        public CharacterDataMsg BuildData()
        {
            CharacterDataMsg msg = default;
            msg.CharacterType = (int)CharacterType;
            foreach (var writableEntity in Components.Values.OfType<IDataWriter<CharacterDataMsg>>())
            {
                writableEntity.WriteData(msg);
            }
            return msg;
        }

        public void WriteData(PlayerDataMsg data)
        {
            data.CharacterData = BuildData();
        }
    }
}