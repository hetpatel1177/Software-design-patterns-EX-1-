using System;


namespace FactoryMethodDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            DocumentCreator pdfCreator = new PdfDocumentCreator();
            Document pdf = pdfCreator.CreateDocument("report");
            pdf.Print();


            DocumentCreator wordCreator = new WordDocumentCreator();
            Document doc = wordCreator.CreateDocument("notes");
            doc.Print();


            Console.WriteLine("Factory Method demo finished.");
        }
    }
}