using DesignPatternsImplementation.Interfaces;

namespace DesignPatternsImplementation.Documents
{
    public class PDFDocument : IDocument
    {
        public void Create()
        {
            Console.WriteLine("PDF Document created.");
        }
    }
}