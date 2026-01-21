using FactoryMethodDemo.Products;

namespace FactoryMethodDemo.Creators
{
    public class DocxCreator : DocumentCreator
    {
        public override IDocument CreateDocument()
        {
            return new DocxDocument();
        }
    }
}
