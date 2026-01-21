using System;

namespace FactoryMethodDemo.Products
{
    public class PdfDocument : IDocument
    {
        public string GetFormat()
        {
            return "PDF";
        }

        public void Open()
        {
            Console.WriteLine("Открытие PDF-документа");
        }

        public void Save()
        {
            Console.WriteLine("Сохранение PDF-документа");
        }
    }
}
