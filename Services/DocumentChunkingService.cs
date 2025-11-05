using ProteinPurificationRAG.Models;

namespace ProteinPurificationRAG.Services
{
    public class DocumentChunkingService
    {
        private const int ChunkSize = 500; // characters per chunk
        private const int ChunkOverlap = 50; // overlap between chunks

        public List<DocumentChunk> ChunkDocuments(List<string> documents, List<string> sourceFiles)
        {
            var chunks = new List<DocumentChunk>();
            
            for (int docIndex = 0; docIndex < documents.Count; docIndex++)
            {
                var document = documents[docIndex];
                var sourceFile = docIndex < sourceFiles.Count ? sourceFiles[docIndex] : $"Document_{docIndex}";
                
                var docChunks = ChunkDocument(document, sourceFile);
                chunks.AddRange(docChunks);
            }

            Console.WriteLine($"Created {chunks.Count} chunks from {documents.Count} documents");
            return chunks;
        }

        private List<DocumentChunk> ChunkDocument(string document, string sourceFile)
        {
            var chunks = new List<DocumentChunk>();
            var chunkIndex = 0;

            for (int i = 0; i < document.Length; i += ChunkSize - ChunkOverlap)
            {
                var remainingLength = document.Length - i;
                var currentChunkSize = Math.Min(ChunkSize, remainingLength);
                
                var chunk = new DocumentChunk
                {
                    Content = document.Substring(i, currentChunkSize),
                    SourceFile = sourceFile,
                    ChunkIndex = chunkIndex++
                };
                
                chunks.Add(chunk);

                if (i + currentChunkSize >= document.Length)
                    break;
            }

            return chunks;
        }
    }
}
