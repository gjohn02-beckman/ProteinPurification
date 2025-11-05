# Protein Purification RAG Expert - Installation Guide

## 🎯 Overview

This project is a RAG (Retrieval-Augmented Generation) application built with:
- **C# / .NET 7.0**: Core framework
- **Semantic Kernel**: Microsoft's LLM orchestration framework
- **Blazor Server**: Interactive web UI
- **Ollama**: Free, local LLM (no API keys needed!)
- **iText7**: PDF processing

## ✅ Prerequisites Checklist

Before running the application, ensure you have:

### 1. ✅ .NET SDK (version 7.0 or later)
**Check if installed:**
```powershell
dotnet --version
```

**If not installed:**
Download from: https://dotnet.microsoft.com/download

### 2. ✅ Ollama (Local LLM Server)
**Check if installed:**
```powershell
ollama --version
```

**If not installed:**
1. Download from: https://ollama.ai/
2. Install the application
3. Pull a model (choose one):
   ```powershell
   # Recommended: Llama 3.2 (best balance of quality and speed)
   ollama pull llama3.2
   
   # Alternative: Mistral (fast and efficient)
   ollama pull mistral
   
   # Alternative: Phi (lightweight, good for lower-end hardware)
   ollama pull phi
   ```

### 3. ✅ Your PDF Documents
- Prepare PDF files related to protein purification
- Documents can include: protocols, manuals, research papers, SOPs
- Files must be text-based PDFs (not scanned images)

## 🚀 Installation Steps

### Step 1: Clone/Download the Project
The project is already in:
```
c:\Prathap\Heckathon\C#\ProteinPurificationRAG\
```

### Step 2: Restore NuGet Packages
```powershell
cd "c:\Prathap\Heckathon\C#\ProteinPurificationRAG"
dotnet restore
```

### Step 3: Add Your PDF Documents
1. Open the `PDFDocuments` folder
2. Copy your protein purification PDF files into this folder
3. The application will automatically load them on startup

Example files to add:
- Protein purification protocols
- Chromatography manuals
- Buffer preparation guides
- Troubleshooting documentation

### Step 4: Start Ollama Server
Open a **new PowerShell window** and run:
```powershell
ollama run llama3.2
```

**Keep this window open!** The Ollama server must be running for the application to work.

You should see output like:
```
>>> Send a message (/? for help)
```

### Step 5: Run the Application
In your original PowerShell window:
```powershell
cd "c:\Prathap\Heckathon\C#\ProteinPurificationRAG"
dotnet run
```

The application will:
1. ✅ Load all PDFs from the PDFDocuments folder
2. ✅ Extract and chunk the text (you'll see progress in console)
3. ✅ Start the web server

### Step 6: Open in Browser
The console will show URLs like:
```
Now listening on: https://localhost:5001
Now listening on: http://localhost:5000
```

Open your browser and navigate to: **https://localhost:5001**

## 🎨 Using the Application

### The Interface
You'll see a ChatGPT-like interface with:
- 🟢 **Green header**: Shows initialization status
- 💬 **Chat area**: Conversation history
- ✍️ **Input box**: Type your questions
- 📌 **Example buttons**: Quick question templates

### Asking Questions

Try these example questions:

**General Chromatography:**
- "What are the main types of chromatography used in protein purification?"
- "Explain the principle of ion exchange chromatography"
- "How does affinity chromatography work?"

**Troubleshooting:**
- "Why is my protein yield low?"
- "How do I improve protein purity?"
- "What causes protein aggregation during purification?"

**Protocols & Methods:**
- "What buffer system should I use for pH 7.4?"
- "How do I equilibrate my column properly?"
- "What are the steps for protein refolding?"

**Document-Specific (after loading PDFs):**
- "What does the document say about buffer preparation?"
- "Summarize the purification protocol from the loaded papers"
- "What columns are recommended in the manual?"

### Chain-of-Thought Responses

The AI provides structured answers:
1. **Analyze the question**: Understanding what you're asking
2. **Review relevant information**: Referencing your PDFs
3. **Apply domain knowledge**: Using protein purification expertise
4. **Provide step-by-step reasoning**: Explaining the logic
5. **Give comprehensive answer**: Practical recommendations

## 🔧 Configuration & Customization

### Change the LLM Model
Edit `Services/RAGService.cs` (line ~20):
```csharp
builder.AddOpenAIChatCompletion(
    modelId: "mistral", // Change to: llama3.2, phi, llama2, etc.
    endpoint: new Uri(ollamaEndpoint),
    apiKey: "not-needed"
);
```

### Adjust Chunk Size
Edit `Services/DocumentChunkingService.cs`:
```csharp
private const int ChunkSize = 500;     // Increase for longer context
private const int ChunkOverlap = 50;   // Increase for better continuity
```

### Modify Expert System Prompt
Edit `Services/RAGService.cs` constructor to customize expertise areas

### Change PDF Folder Location
Edit `Pages/Index.razor` (line ~113):
```csharp
var pdfDirectory = Path.Combine(Directory.GetCurrentDirectory(), "YourFolderName");
```

## ❓ Troubleshooting

### Issue: "Cannot connect to Ollama" or "Error loading model"

**Symptoms:**
- Error message in the chat
- No responses from AI

**Solutions:**
1. **Check Ollama is running:**
   ```powershell
   # Test the server
   curl http://localhost:11434
   ```
   
2. **Restart Ollama:**
   ```powershell
   ollama run llama3.2
   ```

3. **Verify model is installed:**
   ```powershell
   ollama list
   ```

### Issue: "No documents loaded" or Zero chunks

**Symptoms:**
- Warning message: "No PDFs found"
- Chunk count is 0

**Solutions:**
1. Add PDF files to the `PDFDocuments` folder
2. Ensure PDFs are not password-protected
3. Verify PDFs contain text (not just images)
4. Restart the application after adding PDFs

### Issue: Application won't start

**Symptoms:**
- Build errors
- Port already in use

**Solutions:**
1. **Run restore:**
   ```powershell
   dotnet restore
   dotnet clean
   dotnet build
   ```

2. **Change port if 5001 is busy:**
   Edit `Properties/launchSettings.json`

3. **Check .NET version:**
   ```powershell
   dotnet --version
   # Should be 7.0 or higher
   ```

### Issue: Slow responses

**Symptoms:**
- AI takes long to respond
- High CPU usage

**Solutions:**
1. **Use a smaller/faster model:**
   ```powershell
   ollama pull phi
   ```
   Then update the modelId in `RAGService.cs`

2. **Reduce retrieved chunks:**
   Edit `Services/RAGService.cs` line ~47:
   ```csharp
   var relevantChunks = RetrieveRelevantChunks(question, topK: 2); // Reduce from 3
   ```

3. **Lower temperature:**
   Edit `Services/RAGService.cs` line ~52:
   ```csharp
   Temperature = 0.5, // Reduce from 0.7 for faster responses
   ```

### Issue: PDF extraction fails

**Symptoms:**
- Error loading specific PDFs
- Text appears garbled

**Solutions:**
1. Ensure PDF is not encrypted
2. Try a different PDF reader to verify content
3. Re-save PDF with "Save as text-based PDF" option
4. Check console logs for specific error messages

## 🌟 Advanced Features

### Adding Semantic Search (Future Enhancement)

Current implementation uses keyword matching. To add semantic search:

1. Install embedding package:
   ```powershell
   dotnet add package Microsoft.SemanticKernel.Connectors.Memory.Qdrant
   ```

2. Update `RAGService.cs` to use embeddings instead of keyword matching

### Deploying to Production

For production deployment:
1. Use environment-specific configuration
2. Add authentication (Azure AD, IdentityServer)
3. Use cloud LLM services (Azure OpenAI, OpenAI API) instead of Ollama
4. Implement proper error handling and logging
5. Add rate limiting
6. Use a production-grade vector database

### Adding More Document Types

Extend `PDFLoaderService.cs` to support:
- Word documents (.docx) - use `DocumentFormat.OpenXml`
- Text files (.txt) - use `File.ReadAllText`
- Markdown (.md) - use `Markdig`

## 📊 Project Statistics

- **Total Lines of Code**: ~600
- **Services**: 3 (PDF Loader, Chunking, RAG)
- **Models**: 2 (ChatMessage, DocumentChunk)
- **Dependencies**: Semantic Kernel, iText7, Blazor
- **Response Time**: 2-10 seconds (depending on model and hardware)

## 🔒 Privacy & Security

- ✅ **100% Local**: All processing happens on your machine
- ✅ **No API Keys**: No external API calls
- ✅ **Your Data Stays Local**: PDFs never leave your computer
- ✅ **No Telemetry**: No usage tracking or data collection

## 📚 Learning Resources

- **Semantic Kernel Docs**: https://learn.microsoft.com/semantic-kernel/
- **Ollama Models**: https://ollama.ai/library
- **Blazor Tutorial**: https://dotnet.microsoft.com/learn/aspnet/blazor-tutorial
- **RAG Overview**: https://www.pinecone.io/learn/retrieval-augmented-generation/

## 🤝 Support & Community

For help:
1. Check this installation guide
2. Review console logs for errors
3. Test Ollama separately: `ollama run llama3.2`
4. Verify PDFs are readable
5. Check .NET installation: `dotnet --version`

## 🎉 You're Ready!

If everything is set up correctly:
1. ✅ Ollama is running (`ollama run llama3.2`)
2. ✅ PDFs are in the PDFDocuments folder
3. ✅ Application is running (`dotnet run`)
4. ✅ Browser is open to https://localhost:5001

**Start asking questions about protein purification!** 🧬🔬

---

**Built with ❤️ using C# Semantic Kernel**  
**Version 1.0 - November 2025**
