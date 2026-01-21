using System;

namespace FactoryMethodDemo.Products
{
    public class DocxDocument : IDocument
    {
        public string GetFormat()
        {
            return "DOCX";
        }

        public void Open()
        {
            Console.WriteLine("Открытие DOCX-документа");
        }

        public void Save()
        {
            Console.WriteLine("Сохранение DOCX-документа");
        }
    }
}
