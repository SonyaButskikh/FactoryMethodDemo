using FactoryMethodDemo.Products;

namespace FactoryMethodDemo.Creators
{
    public class XlsxCreator : DocumentCreator
    {
        public override IDocument CreateDocument()
        {
            return new XlsxDocument();
        }
    }
}
