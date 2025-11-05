namespace ProteinPurificationRAG.Models
{
    public class DocumentChunk
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Content { get; set; } = string.Empty;
        public string SourceFile { get; set; } = string.Empty;
        public int ChunkIndex { get; set; }
        public float[]? Embedding { get; set; }
    }
}
