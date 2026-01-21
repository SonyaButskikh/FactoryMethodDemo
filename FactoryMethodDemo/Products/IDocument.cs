namespace FactoryMethodDemo.Products
{
    public interface IDocument
    {
        string GetFormat();
        void Open();
        void Save();
    }
}
