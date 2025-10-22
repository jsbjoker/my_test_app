using Auto_Gladiators.Game.Scripts.Players;
using Modules.DataBuilder;
using Modules.Entities;

namespace Auto_Gladiators.Game.Scripts.Characters
{
    public interface ICharacter : IEntityContainer<ICharacterEntity>, IDataBuilder<CharacterDataMsg>, IDataWriter<PlayerDataMsg>, IEntity
    {
        ECharacter CharacterType { get; }
    }
}