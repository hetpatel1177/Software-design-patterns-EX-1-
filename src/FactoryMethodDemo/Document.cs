using System;


namespace FactoryMethodDemo
{
    public abstract class Document
    {
        public string Name { get; }
        protected Document(string name) { Name = name; }
        public abstract void Print();
    }
}