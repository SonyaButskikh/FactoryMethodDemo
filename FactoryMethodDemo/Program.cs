using FactoryMethodDemo.Creators;
using System;

namespace FactoryMethodDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            DocumentCreator pdfCreator = new PdfCreator();
            DocumentCreator docxCreator = new DocxCreator();
            DocumentCreator xlsxCreator = new XlsxCreator();

            pdfCreator.SomeOperation();
            docxCreator.SomeOperation();
            xlsxCreator.SomeOperation();

            Console.ReadLine();
        }
    }
}
