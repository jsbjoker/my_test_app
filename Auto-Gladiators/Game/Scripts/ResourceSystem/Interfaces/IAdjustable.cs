namespace Auto_Gladiators.Game.Scripts.ResourceSystem
{
    public interface IAdjustable<in T>
    {
        void Adjust(T value);
    }
    
    public interface IKeyAdjustable<in TKey, in TValue>
    {
        void Adjust(TKey key, TValue value);
    }
}