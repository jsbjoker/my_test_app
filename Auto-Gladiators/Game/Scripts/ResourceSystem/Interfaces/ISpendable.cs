namespace Auto_Gladiators.Game.Scripts.ResourceSystem
{
    public interface ISpendable<in T>
    {
        void Spend(T value);
    }
    
    public interface IKeySpendable<in TKey, in TValue>
    {
        void Spend(TKey key, TValue value);
    }
}