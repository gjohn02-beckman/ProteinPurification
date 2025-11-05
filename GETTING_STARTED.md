# 🚀 GETTING STARTED

Welcome to your **Protein Purification RAG Expert AI**!

This guide will get you up and running in **5 minutes**.

---

## 📋 What You Need

Before starting, make sure you have:

1. ✅ **Windows PC** (Windows 10/11)
2. ✅ **.NET 7.0 or later** - [Download here](https://dotnet.microsoft.com/download)
3. ✅ **Ollama** - [Download here](https://ollama.ai/)
4. ✅ **PDF Documents** about protein purification (optional but recommended)

---

## 🎯 Option 1: Automated Setup (Recommended)

### Step 1: Run the Setup Script

Open **PowerShell** in the project directory and run:

```powershell
.\setup.ps1
```

The script will:
- ✅ Check if .NET is installed
- ✅ Check if Ollama is installed and running
- ✅ Install an LLM model if needed
- ✅ Count your PDF documents
- ✅ Restore packages and build the project
- ✅ Offer to start the application

**That's it!** The script does everything for you.

---

## 🎯 Option 2: Manual Setup

### Step 1: Install Ollama

1. Download Ollama from **https://ollama.ai/**
2. Install the application
3. Open a terminal and run:
   ```powershell
   ollama pull llama3.2
   ```
4. Start Ollama:
   ```powershell
   ollama run llama3.2
   ```

### Step 2: Add Your PDFs

1. Open the `PDFDocuments` folder
2. Copy your protein purification PDF files there
3. Supported: protocols, manuals, research papers, guides

### Step 3: Run the Application

```powershell
cd "c:\Prathap\Heckathon\C#\ProteinPurificationRAG"
dotnet restore
dotnet run
```

### Step 4: Open in Browser

When you see:
```
Now listening on: https://localhost:5001
```

Open your browser to: **https://localhost:5001**

---

## 💬 Start Chatting!

Once the app is running, try these questions:

### 🔰 Beginner Questions
- "What is protein purification?"
- "What are the main types of chromatography?"
- "How does ion exchange work?"

### 🔧 Practical Questions
- "What buffer should I use for pH 7.4?"
- "How do I prevent protein aggregation?"
- "What's the difference between IEX and HIC?"

### 🐛 Troubleshooting
- "Why is my protein yield low?"
- "How do I improve purity?"
- "What causes high back pressure?"

### 📚 Document Questions (if you loaded PDFs)
- "What does the manual say about column regeneration?"
- "Summarize the purification protocol"
- "What flow rates are recommended?"

---

## 📖 Documentation Overview

| File | What's Inside |
|------|---------------|
| **README.md** | Project overview and features |
| **INSTALLATION.md** | Detailed setup guide with troubleshooting |
| **QUICKSTART.md** | 3-step quick start |
| **SAMPLE_QUESTIONS.md** | Example Q&A with response formats |
| **PROJECT_SUMMARY.md** | Complete technical overview |
| **This file** | Getting started guide |

---

## ❓ Common Issues

### "Cannot connect to Ollama"
**Fix**: Make sure Ollama is running
```powershell
ollama run llama3.2
```

### "No PDFs found"
**Fix**: Add PDF files to the `PDFDocuments` folder and restart

### Port 5001 already in use
**Fix**: The app will try port 5000. Check the console for the actual URL.

### Application won't start
**Fix**: Run these commands:
```powershell
dotnet restore
dotnet clean
dotnet build
dotnet run
```

---

## 🎨 What You'll See

### On Startup:
- 🟢 **Green header** showing "Ready!" when PDFs are loaded
- 👋 **Welcome message** from the AI
- 📊 **Status**: Shows how many documents and chunks loaded

### While Chatting:
- 💭 **Your questions** in white bubbles
- 🤖 **AI responses** in green bubbles with structured reasoning
- ⏱️ **Timestamps** for each message
- 🔵 **Typing indicator** while AI is thinking

### Response Format:
Every AI answer includes:
1. Question analysis
2. Document references (if available)
3. Expert knowledge application
4. Step-by-step reasoning
5. Comprehensive answer with recommendations

---

## ⚙️ Quick Tips

### Get Better Answers:
- ✅ Be specific in your questions
- ✅ Provide context (e.g., "I'm purifying a 50kDa protein...")
- ✅ Ask follow-up questions for clarification
- ✅ Reference your loaded documents

### Improve Performance:
- Use a smaller model like `phi` for faster responses
- Reduce chunk count in `RAGService.cs`
- Lower the temperature setting

### Add More Knowledge:
- Just drop more PDFs in the `PDFDocuments` folder
- Restart the application to reload

---

## 🎓 Learning Path

1. **Start Simple**: Ask basic chromatography questions
2. **Get Specific**: Ask about your exact purification challenge
3. **Reference Docs**: Ask what your loaded PDFs say
4. **Troubleshoot**: Get help solving real problems
5. **Compare Methods**: Ask for pros/cons of different approaches

---

## 🔄 Next Steps

### Today:
- ✅ Install Ollama
- ✅ Add your first PDF
- ✅ Ask 3-5 questions
- ✅ Explore the responses

### This Week:
- ✅ Add more PDFs to build knowledge base
- ✅ Try different types of questions
- ✅ Customize the system prompt for your needs
- ✅ Share with colleagues

### Advanced:
- ✅ Implement vector embeddings for better retrieval
- ✅ Add authentication for multi-user deployment
- ✅ Connect to Azure OpenAI for production use
- ✅ Export conversations to PDF

---

## 💡 Pro Tips

1. **Keep Ollama Running**: The app needs Ollama server to be active
2. **Add Quality PDFs**: Better documents = better answers
3. **Ask Follow-ups**: The AI maintains conversation context
4. **Use Examples**: Click the example question buttons to get started
5. **Check Console**: Errors and debug info appear in the terminal

---

## 🎉 You're Ready!

Everything is set up and ready to use. Your Protein Purification Expert AI is waiting to help!

**Quick Checklist:**
- [ ] Ollama installed and running (`ollama run llama3.2`)
- [ ] PDFs added to `PDFDocuments` folder (optional)
- [ ] Application running (`dotnet run`)
- [ ] Browser open to https://localhost:5001

**Now start asking your protein purification questions!** 🧬🔬

---

## 📞 Need Help?

1. Check `INSTALLATION.md` for detailed troubleshooting
2. Review `SAMPLE_QUESTIONS.md` for example usage
3. Look at console logs for error details
4. Verify Ollama is running: `curl http://localhost:11434`

---

**Happy Purifying! May your yields be high and your purity be even higher!** ✨
