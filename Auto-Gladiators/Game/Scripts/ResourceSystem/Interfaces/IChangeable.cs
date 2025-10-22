namespace Auto_Gladiators.Game.Scripts.ResourceSystem
{
    public interface IChangeable<in T> : IAdjustable<T>, ISpendable<T>, ISettable<T>
    {
        
    }
    
    public interface IKeyChangeable<in TKey, in TValue> : IKeyAdjustable<TKey, TValue>, IKeySpendable<TKey, TValue>, IKeySettable<TKey, TValue>
    {
        
    }
}