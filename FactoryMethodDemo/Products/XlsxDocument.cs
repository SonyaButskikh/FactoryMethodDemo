using System;

namespace FactoryMethodDemo.Products
{
    public class XlsxDocument : IDocument
    {
        public string GetFormat()
        {
            return "XLSX";
        }

        public void Open()
        {
            Console.WriteLine("Открытие XLSX-документа");
        }

        public void Save()
        {
            Console.WriteLine("Сохранение XLSX-документа");
        }
    }
}
