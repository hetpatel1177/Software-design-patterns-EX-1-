namespace FactoryMethodDemo
{
    public abstract class DocumentCreator
    {
        public abstract Document CreateDocument(string name);
    }


    public class PdfDocumentCreator : DocumentCreator
    {
        public override Document CreateDocument(string name)
        {
            // complex creation logic could go here
            return new PdfDocument(name);
        }
    }


    public class WordDocumentCreator : DocumentCreator
    {
        public override Document CreateDocument(string name)
        {
            return new WordDocument(name);
        }
    }
}