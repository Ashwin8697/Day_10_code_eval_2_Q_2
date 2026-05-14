using DesignPatternsImplementation.Factory;
using DesignPatternsImplementation.Interfaces;

DocumentFactory factory = new DocumentFactory();

Console.WriteLine("Enter document type: pdf / word");
string documentType = Console.ReadLine() ?? "";

try
{
    IDocument document = factory.CreateDocument(documentType);

    document.Create();
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}