using FactoryMethodDemo.Products;
using System;

namespace FactoryMethodDemo.Creators
{
    public abstract class DocumentCreator
    {
        // ФАБРИЧНЫЙ МЕТОД
        public abstract IDocument CreateDocument();

        // Метод, использующий фабричный метод
        public void SomeOperation()
        {
            IDocument document = CreateDocument();
            Console.WriteLine($"Создан документ формата: {document.GetFormat()}");
            document.Open();
            document.Save();
            Console.WriteLine();
        }
    }
}
