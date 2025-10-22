namespace Auto_Gladiators.Game.Scripts.ResourceSystem
{
    public interface ISettable<in T> 
    {
        void Set(T value);
    }
    
    public interface IKeySettable<in TKey, in TValue>
    {
        void Set(TKey key, TValue value);
    }
}