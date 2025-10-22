namespace Modules.Factories
{
    public interface ISubFactory<in T, in TK>
    {
        int BuildOrder { get; }
        void Build(T obj, TK context);
    }
}