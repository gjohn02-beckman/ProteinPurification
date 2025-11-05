using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

namespace ProteinPurificationRAG.Services
{
    public class PDFLoaderService
    {
        public List<string> LoadPDFsFromDirectory(string directoryPath)
        {
            var documents = new List<string>();

            if (!Directory.Exists(directoryPath))
            {
                Console.WriteLine($"Directory not found: {directoryPath}");
                return documents;
            }

            var pdfFiles = Directory.GetFiles(directoryPath, "*.pdf");

            foreach (var pdfFile in pdfFiles)
            {
                try
                {
                    var text = ExtractTextFromPDF(pdfFile);
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        documents.Add(text);
                        Console.WriteLine($"Loaded: {Path.GetFileName(pdfFile)} ({text.Length} characters)");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading {pdfFile}: {ex.Message}");
                }
            }

            return documents;
        }

        private string ExtractTextFromPDF(string pdfPath)
        {
            using var pdfReader = new PdfReader(pdfPath);
            using var pdfDocument = new PdfDocument(pdfReader);
            
            var text = new System.Text.StringBuilder();
            
            for (int i = 1; i <= pdfDocument.GetNumberOfPages(); i++)
            {
                var page = pdfDocument.GetPage(i);
                var strategy = new SimpleTextExtractionStrategy();
                var pageText = PdfTextExtractor.GetTextFromPage(page, strategy);
                text.AppendLine(pageText);
            }

            return text.ToString();
        }
    }
}
