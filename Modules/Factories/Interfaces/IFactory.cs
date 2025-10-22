namespace Modules.Factories
{
    public interface IFactory<out T, in TK>
    {
        T Create(TK context);
    }
}