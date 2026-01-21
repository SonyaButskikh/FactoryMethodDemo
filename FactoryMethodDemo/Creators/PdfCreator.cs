using FactoryMethodDemo.Products;

namespace FactoryMethodDemo.Creators
{
    public class PdfCreator : DocumentCreator
    {
        public override IDocument CreateDocument()
        {
            return new PdfDocument();
        }
    }
}
