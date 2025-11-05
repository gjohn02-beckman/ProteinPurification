# Protein Purification RAG Expert AI

A RAG (Retrieval-Augmented Generation) application built with C# Semantic Kernel that acts as an expert protein purification consultant. The system uses Chain-of-Thought reasoning to provide detailed, step-by-step answers to your protein purification questions.

## Features

✅ **RAG Architecture**: Loads and indexes PDF documents about protein purification  
✅ **Semantic Kernel**: Powered by Microsoft Semantic Kernel framework  
✅ **Local LLM**: Uses Ollama for free, local AI inference (no API keys needed)  
✅ **Chain-of-Thought**: Provides step-by-step reasoning in responses  
✅ **ChatGPT-like UI**: Clean, modern Blazor interface  
✅ **PDF Processing**: Automatically extracts and chunks text from PDFs  
✅ **Context-Aware**: Retrieves relevant document sections to answer questions  

## Prerequisites

### 1. Install Ollama

Download and install Ollama from: https://ollama.ai/

After installation, pull a model (recommended: llama3.2):

```bash
ollama pull llama3.2
```

Alternative models you can use:
- `ollama pull mistral`
- `ollama pull phi`
- `ollama pull llama2`

### 2. .NET 7.0 SDK or later

Download from: https://dotnet.microsoft.com/download

## Setup Instructions

### Step 1: Add Your PDF Documents

1. Navigate to the `PDFDocuments` folder in the project root
2. Copy your protein purification PDF documents into this folder
3. Supported formats: Any standard PDF files

Example PDFs you might add:
- Protein purification protocols
- Chromatography manuals
- Buffer preparation guides
- Troubleshooting documents
- Research papers on purification techniques

### Step 2: Start Ollama

Make sure Ollama is running with your chosen model:

```bash
ollama run llama3.2
```

This starts the Ollama server on `http://localhost:11434`

### Step 3: Run the Application

```bash
cd ProteinPurificationRAG
dotnet restore
dotnet run
```

The application will:
1. Load all PDFs from the `PDFDocuments` folder
2. Extract and chunk the text
3. Start the web server (usually at `https://localhost:5001` or `http://localhost:5000`)

### Step 4: Open in Browser

Navigate to the URL shown in the console (typically `https://localhost:5001`)

## Usage

### Asking Questions

The AI expert can answer questions like:

- **"What are the main types of chromatography used in protein purification?"**
- **"How do I troubleshoot low protein yield in my purification?"**
- **"What buffer system should I use for pH 7.4 protein purification?"**
- **"Explain the differences between ion exchange and affinity chromatography"**
- **"What are the best practices for column packing?"**
- **"How do I scale up my purification from lab to production scale?"**

### Chain-of-Thought Responses

The AI will provide structured responses following these steps:
1. **Analyze the question** - Breaking down what's being asked
2. **Review relevant information** - Referencing loaded documents
3. **Apply domain knowledge** - Using protein purification expertise
4. **Provide step-by-step reasoning** - Explaining the thought process
5. **Give comprehensive answer** - Including practical recommendations

## Architecture

### Project Structure

```
ProteinPurificationRAG/
├── Models/
│   ├── ChatMessage.cs          # Chat message data structure
│   └── DocumentChunk.cs        # Document chunk with metadata
├── Services/
│   ├── PDFLoaderService.cs     # PDF text extraction
│   ├── DocumentChunkingService.cs  # Text chunking logic
│   └── RAGService.cs           # Main RAG orchestration
├── Pages/
│   └── Index.razor             # Main chat UI
├── PDFDocuments/               # Place your PDFs here
└── wwwroot/css/
    └── chat.css                # ChatGPT-like styling
```

### Technologies Used

- **C# / .NET 7.0**: Core framework
- **Blazor Server**: Interactive web UI
- **Semantic Kernel**: LLM orchestration
- **iText7**: PDF text extraction
- **Ollama**: Local LLM inference
- **Bootstrap Icons**: UI icons

## Configuration

### Change LLM Model

Edit `Services/RAGService.cs` line ~20:

```csharp
builder.AddOpenAIChatCompletion(
    modelId: "llama3.2", // Change to "mistral", "phi", etc.
    endpoint: new Uri(ollamaEndpoint),
    apiKey: "not-needed"
);
```

### Adjust Chunk Size

Edit `Services/DocumentChunkingService.cs`:

```csharp
private const int ChunkSize = 500;     // characters per chunk
private const int ChunkOverlap = 50;   // overlap between chunks
```

### Modify System Prompt

Edit `Services/RAGService.cs` in the constructor to customize the AI's expertise and response style.

## Troubleshooting

### "Error: Unable to connect to Ollama"

**Solution**: Make sure Ollama is running:
```bash
ollama run llama3.2
```

### "No documents loaded"

**Solution**: Add PDF files to the `PDFDocuments` folder and restart the application.

### "PDF extraction failed"

**Solution**: Ensure PDFs are not password-protected or encrypted. Try a different PDF.

### Model running slowly

**Solution**: 
- Use a smaller model like `phi` or `llama2`
- Reduce the chunk size or number of retrieved chunks in `RAGService.cs`

## Customization

### Add More Document Types

Extend `PDFLoaderService.cs` to support other formats:
- Word documents (.docx)
- Text files (.txt)
- Markdown files (.md)

### Improve Retrieval

Current implementation uses simple keyword matching. You can enhance it with:
- Embedding-based semantic search
- Vector databases (Qdrant, Pinecone, Chroma)
- Re-ranking models

### Deploy to Production

For production deployment:
1. Use a proper vector database
2. Add authentication/authorization
3. Implement rate limiting
4. Consider using cloud LLM services (Azure OpenAI, OpenAI API)

## License

This project is provided as-is for educational and research purposes.

## Support

For issues or questions:
1. Check Ollama is running: `curl http://localhost:11434`
2. Verify PDFs are in the PDFDocuments folder
3. Check console logs for detailed error messages

---

**Built with ❤️ using C# Semantic Kernel**
