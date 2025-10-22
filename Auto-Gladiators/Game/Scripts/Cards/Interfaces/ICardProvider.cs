namespace Auto_Gladiators.Game.Scripts.Cards
{
    public interface ICardProvider
    {
        T GetCard<T>() where T : ICard;
    }
}