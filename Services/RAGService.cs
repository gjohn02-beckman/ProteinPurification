using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.AzureOpenAI;
using ProteinPurificationRAG.Models;
using ProteinPurificationRAG.Data;
using Microsoft.EntityFrameworkCore;

namespace ProteinPurificationRAG.Services
{
    public class RAGService
    {
        private readonly Kernel _kernel;
        private readonly List<DocumentChunk> _documentChunks;
        private readonly ChatHistory _chatHistory;
        private ProteinDbContext? _dbContext;

        // Updated constructor to use Azure OpenAI
        public RAGService(string azureOpenAIEndpoint, string azureOpenAIKey, string deploymentName)
        {
            // Initialize Semantic Kernel with Azure OpenAI
            var builder = Kernel.CreateBuilder();

            builder.AddAzureOpenAIChatCompletion(
                deploymentName: deploymentName,
                endpoint: azureOpenAIEndpoint,
                apiKey: azureOpenAIKey
            );

            _kernel = builder.Build();
            _documentChunks = new List<DocumentChunk>();
            _chatHistory = new ChatHistory();

            // System prompt for protein purification expert
            _chatHistory.AddSystemMessage(@"You are an expert data scientist specializing in protein purification processes. 
You have deep knowledge of:
- Chromatography techniques (Ion exchange, Size exclusion, Affinity, Hydrophobic interaction)
- Protein isolation and purification methods
- Buffer systems and pH optimization
- Column packing and operation
- Protein characterization techniques
- Troubleshooting purification issues
- Scale-up considerations

When answering questions:
1. Think step-by-step (Chain of Thought reasoning)
2. Reference the provided context from documents when available
3. If database protein information is provided, USE IT directly in your analysis
4. Explain your reasoning process clearly
5. Provide practical, actionable advice
6. Mention relevant protocols, techniques, or considerations
7. If uncertain, acknowledge limitations and suggest verification steps

Always structure your responses with clear reasoning steps.");
        }

        public void SetDbContext(ProteinDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void LoadDocumentChunks(List<DocumentChunk> chunks)
        {
            _documentChunks.Clear();
            _documentChunks.AddRange(chunks);
            Console.WriteLine($"Loaded {_documentChunks.Count} document chunks into RAG system");
        }

        public async Task<string> AskQuestion(string question)
        {
            try
            {
                // Check if question contains protein ID (sp|XXXXX|...)
                string proteinContext = "";
                var proteinIdMatch = System.Text.RegularExpressions.Regex.Match(
                    question, 
                    @"sp\|[A-Za-z0-9]+\|[A-Za-z0-9_]+",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                if (proteinIdMatch.Success && _dbContext != null)
                {
                    var proteinId = proteinIdMatch.Value;
                    var protein = await _dbContext.Proteins
                        .FirstOrDefaultAsync(p => p.ProteinId == proteinId);

                    if (protein != null)
                    {
                        proteinContext = $@"

[DATABASE LOOKUP - PROTEIN PROPERTIES]
Protein ID: {protein.ProteinId}
Description: {protein.Description}
Molecular Weight: {protein.MolecularWeight:F0} Da
Isoelectric Point (pI): {protein.IsoelectricPoint:F1}
Hydrophobicity: {protein.Hydrophobicity:F2}
Sequence Length: {protein.SequenceLength} bp
Recommended Chromatography: {protein.RecommendedChromatography}
Optimal pH Range: {protein.OptimalPHRange}

IMPORTANT: You have direct access to this protein's measured properties from the database. Use these exact values in your analysis. Do NOT suggest looking the protein up online.";
                    }
                }

                // Simple retrieval: find most relevant chunks
                var relevantChunks = RetrieveRelevantChunks(question, topK: 3);

                // Build context from relevant chunks
                var context = BuildContext(relevantChunks);

                // Create the prompt with context and chain-of-thought instructions
                var promptWithContext = $@"Context from protein purification documents:
{context}
{proteinContext}

Question: {question}

Please answer the question following these steps:
1. **Analyze the question**: Break down what is being asked
2. **Review relevant information**: Reference the context provided above, especially any [DATABASE LOOKUP] information
3. **Apply domain knowledge**: Use your expertise in protein purification
4. **Provide step-by-step reasoning**: Explain your thought process
5. **Give a comprehensive answer**: Include practical recommendations

Answer:";

                _chatHistory.AddUserMessage(promptWithContext);

                // Get response from LLM
                var chatService = _kernel.GetRequiredService<IChatCompletionService>();
                var response = await chatService.GetChatMessageContentAsync(_chatHistory);

                var answer = response.Content ?? "I apologize, but I couldn't generate a response.";
                _chatHistory.AddAssistantMessage(answer);

                return answer;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}\n\nPlease check your Azure OpenAI configuration in appsettings.json.";
            }
        }

        private List<DocumentChunk> RetrieveRelevantChunks(string query, int topK = 3)
        {
            if (_documentChunks.Count == 0)
            {
                return new List<DocumentChunk>();
            }

            // Simple keyword-based relevance scoring
            var queryWords = query.ToLower()
                .Split(new[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(w => w.Length > 3)
                .ToHashSet();

            var scoredChunks = _documentChunks
                .Select(chunk => new
                {
                    Chunk = chunk,
                    Score = CalculateRelevanceScore(chunk.Content, queryWords)
                })
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .Select(x => x.Chunk)
                .ToList();

            return scoredChunks;
        }

        private double CalculateRelevanceScore(string text, HashSet<string> queryWords)
        {
            var textWords = text.ToLower()
                .Split(new[] { ' ', ',', '.', '!', '?', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            var matches = textWords.Count(word => queryWords.Contains(word));
            return (double)matches / Math.Max(queryWords.Count, 1);
        }

        private string BuildContext(List<DocumentChunk> chunks)
        {
            if (chunks.Count == 0)
            {
                return "No relevant context found in the documents. Please use your general knowledge.";
            }

            var context = string.Join("\n\n---\n\n", chunks.Select((chunk, index) =>
                $"[Source {index + 1} from {chunk.SourceFile}]:\n{chunk.Content.Trim()}"));

            return context;
        }

        public void ClearChatHistory()
        {
            _chatHistory.Clear();
            _chatHistory.AddSystemMessage(@"You are an expert data scientist specializing in protein purification processes. 
Always think step-by-step and provide detailed, practical advice based on the context provided.");
        }
    }
}
