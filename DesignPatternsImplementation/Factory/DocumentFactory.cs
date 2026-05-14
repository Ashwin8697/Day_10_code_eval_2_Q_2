using DesignPatternsImplementation.Documents;
using DesignPatternsImplementation.Interfaces;

namespace DesignPatternsImplementation.Factory
{
    public class DocumentFactory
    {
        public IDocument CreateDocument(string documentType)
        {
            if (documentType.ToLower() == "pdf")
            {
                return new PDFDocument();
            }
            else if (documentType.ToLower() == "word")
            {
                return new WordDocument();
            }
            else
            {
                throw new ArgumentException("Invalid document type.");
            }
        }
    }
}