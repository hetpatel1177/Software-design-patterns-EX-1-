using System;


namespace FactoryMethodDemo
{
    public class PdfDocument : Document
    {
        public PdfDocument(string name) : base(name) { }
        public override void Print()
        {
        Console.WriteLine($"Printing PDF document '{Name}' (PDF renderer)...");
        }
    }
}