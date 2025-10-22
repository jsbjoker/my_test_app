namespace Modules.DataBuilder
{
    public interface IDataWriter<in TData>
    {
        void WriteData(TData data);
    }
}