# Quick Start Guide

## 🚀 Get Started in 3 Steps

### Step 1: Install Ollama
1. Download from https://ollama.ai/
2. Install and run: `ollama pull llama3.2`
3. Start the model: `ollama run llama3.2`

### Step 2: Add Your PDFs
- Copy your protein purification PDF documents to the `PDFDocuments` folder
- The system will automatically load and index them on startup

### Step 3: Run the Application
```bash
dotnet run
```
Then open your browser to the URL shown (typically https://localhost:5001)

---

## 📝 Example Questions to Try

After loading your PDFs, ask:

1. **General Knowledge**
   - "What are the main types of chromatography?"
   - "How does ion exchange chromatography work?"

2. **Troubleshooting**
   - "Why is my protein yield low?"
   - "How do I improve protein purity?"

3. **Protocols**
   - "What buffer should I use for pH 7.4?"
   - "How do I equilibrate my column?"

4. **Document-Specific** (after loading PDFs)
   - "What does the document say about buffer preparation?"
   - "Summarize the purification protocol from the loaded papers"

---

## 🔧 Configuration

### Using a Different Model
Edit `Services/RAGService.cs` line 20:
```csharp
modelId: "mistral", // or "phi", "llama2", etc.
```

### Changing PDF Location
The default folder is `PDFDocuments/` in the project root.
To change it, edit `Pages/Index.razor` line ~113:
```csharp
var pdfDirectory = Path.Combine(Directory.GetCurrentDirectory(), "YourFolder");
```

---

## ❓ Troubleshooting

**Issue**: Cannot connect to Ollama  
**Fix**: Ensure Ollama is running: `ollama run llama3.2`

**Issue**: No PDFs loaded  
**Fix**: Add .pdf files to the PDFDocuments folder

**Issue**: Application won't start  
**Fix**: Run `dotnet restore` then `dotnet run`

---

## 🎯 Features

✅ Loads PDFs automatically  
✅ Chunks documents for efficient retrieval  
✅ Uses Chain-of-Thought reasoning  
✅ Beautiful ChatGPT-like interface  
✅ No API keys required (100% local)  
✅ Expert protein purification knowledge  

---

**Enjoy your AI Protein Purification Expert!** 🧬🔬
