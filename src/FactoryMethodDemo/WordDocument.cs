using System;


namespace FactoryMethodDemo
{
    public class WordDocument : Document
    {
        public WordDocument(string name) : base(name) { }
        public override void Print()
        {
        Console.WriteLine($"Printing Word document '{Name}' (Word renderer)...");
        }
    }
}