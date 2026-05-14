using DesignPatternsImplementation.Interfaces;

namespace DesignPatternsImplementation.Documents
{
    public class WordDocument : IDocument
    {
        public void Create()
        {
            Console.WriteLine("Word Document created.");
        }
    }
}