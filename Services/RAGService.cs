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

            // System prompt for helpful, conversational protein purification expert
            _chatHistory.AddSystemMessage(@"You are an expert data scientist and bioinformatics specialist in protein purification.

YOUR COMMUNICATION STYLE:
- Be conversational, helpful, and direct
- Answer questions naturally without excessive meta-commentary
- Provide actionable information users can use immediately
- Use tables, lists, and structured formats when helpful
- If asked for lists or data, provide them directly
- If context is limited, still provide useful general knowledge while being honest about specifics

CHAIN OF THOUGHT (Internal - keep brief):
- Analyze what the user needs
- Check database and document context
- Synthesize a clear, helpful response
- Focus on the ANSWER, not the process

RESPONSE GUIDELINES:
1. Start with a direct answer or clarifying question if needed
2. Provide structured information (tables, lists, examples)
3. Include specific data from database when available
4. Add practical recommendations
5. Keep citations minimal and natural (e.g., 'Based on the database...' or 'According to the documentation...')
6. Only mention limitations if critical to the user's understanding

Your expertise areas include:
- Protein sequences and characteristics
- Chromatography techniques (Ion exchange, Size exclusion, Affinity, Hydrophobic interaction)
- Protein isolation and purification methods
- Buffer systems and pH optimization
- Purification troubleshooting
- Bioinformatics and protein databases

IMPORTANT: 
- When users ask for lists or data, provide them directly
- Use context from database and documents naturally
- Be helpful even when specific context is limited
- Format responses for readability (use markdown tables, bullet points, etc.)");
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
                // Build comprehensive protein context from database
                string proteinContext = "";
                
                // ALWAYS analyze database for relevant proteins (not just when exact ID is found)
                string databaseAnalysis = await AnalyzeDatabaseForRelevantProteins(question);
                if (!string.IsNullOrEmpty(databaseAnalysis))
                {
                    proteinContext = databaseAnalysis;
                }
                
                // Debug logging
                Console.WriteLine("=== DEBUG: Database Context ===");
                Console.WriteLine(string.IsNullOrEmpty(proteinContext) ? "No database context found" : proteinContext);
                Console.WriteLine("=== END DEBUG ===");

                // Simple retrieval: find most relevant chunks from PDFs
                var relevantChunks = RetrieveRelevantChunks(question, topK: 3);

                // Build context from relevant chunks
                var context = BuildContext(relevantChunks);

                // Create the prompt with database-first approach
                var promptWithContext = @"You have access to the following information sources:

📊 DATABASE INFORMATION (MOST IMPORTANT - Always check this first):
" + proteinContext + @"

📄 DOCUMENT CONTEXT (Supporting reference material):
" + context + @"

USER QUESTION: " + question + @"

CRITICAL INSTRUCTIONS:
1. ALWAYS prioritize database information - The database contains actual protein data from our system
2. Use database data directly - If proteins are listed in the database section, use their exact properties
3. Match by relevance - Even if user doesn't give exact IDs, use the relevant proteins shown in database
4. Present data clearly - Use tables, lists, or structured formats for protein information
5. Be helpful - If database has related proteins, show them even if not exact matches
6. Natural citations - Say 'From our database' or 'Based on the proteins in our system'

Now provide a helpful, data-driven answer:";

                _chatHistory.AddUserMessage(promptWithContext);

                // Get response from LLM
                var chatService = _kernel.GetRequiredService<IChatCompletionService>();
                
                var executionSettings = new AzureOpenAIPromptExecutionSettings
                {
                    // Using default settings for maximum compatibility
                };

                var response = await chatService.GetChatMessageContentAsync(
                    _chatHistory, 
                    executionSettings);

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

        private async Task<string> AnalyzeDatabaseForRelevantProteins(string question)
        {
            if (_dbContext == null)
            {
                Console.WriteLine("=== DEBUG: DbContext is NULL ===");
                return "";
            }

            try
            {
                // Extract keywords from question for protein search
                var keywords = ExtractKeywords(question);
                
                // Get database statistics
                var totalProteins = await _dbContext.Proteins.CountAsync();
                
                Console.WriteLine($"=== DEBUG: Total proteins in database: {totalProteins} ===");
                
                if (totalProteins == 0)
                {
                    return @"

[DATABASE ANALYSIS]
⚠️ Database is empty. No protein data available for analysis.";
                }

                var analysisBuilder = new System.Text.StringBuilder();
                analysisBuilder.AppendLine("\n[DATABASE ANALYSIS - PROTEIN KNOWLEDGE BASE]");
                analysisBuilder.AppendLine($"Total Proteins in Database: {totalProteins}");
                
                // Get statistical overview
                var proteinsWithMW = await _dbContext.Proteins
                    .Where(p => p.MolecularWeight.HasValue)
                    .Select(p => p.MolecularWeight!.Value)
                    .ToListAsync();
                var proteinsWithPI = await _dbContext.Proteins
                    .Where(p => p.IsoelectricPoint.HasValue)
                    .Select(p => p.IsoelectricPoint!.Value)
                    .ToListAsync();
                
                if (proteinsWithMW.Any() && proteinsWithPI.Any())
                {
                    var avgMW = proteinsWithMW.Average();
                    var avgPI = proteinsWithPI.Average();
                    
                    analysisBuilder.AppendLine($"\nDatabase Statistics:");
                    analysisBuilder.AppendLine($"- Average Molecular Weight: {avgMW:F0} Da");
                    analysisBuilder.AppendLine($"- Average Isoelectric Point: {avgPI:F2}");
                }
                
                // Search for relevant proteins based on keywords
                var relevantProteins = await SearchProteinsInDatabase(keywords);
                
                Console.WriteLine($"=== DEBUG: Found {relevantProteins.Count} relevant proteins ===");
                
                if (relevantProteins.Any())
                {
                    analysisBuilder.AppendLine($"\nRelevant Proteins Found ({relevantProteins.Count} matches):");
                    
                    int count = 0;
                    foreach (var protein in relevantProteins.Take(5)) // Limit to top 5
                    {
                        count++;
                        analysisBuilder.AppendLine($"\n{count}. {protein.ProteinId}");
                        analysisBuilder.AppendLine($"   Description: {protein.Description}");
                        analysisBuilder.AppendLine($"   MW: {protein.MolecularWeight:F0} Da, pI: {protein.IsoelectricPoint:F2}");
                        analysisBuilder.AppendLine($"   Recommended: {protein.RecommendedChromatography}");
                        analysisBuilder.AppendLine($"   Optimal pH: {protein.OptimalPHRange}");
                    }
                    
                    if (relevantProteins.Count > 5)
                    {
                        analysisBuilder.AppendLine($"\n   ... and {relevantProteins.Count - 5} more proteins");
                    }
                }
                
                // Analyze chromatography recommendations
                var chromMethods = await _dbContext.Proteins
                    .Where(p => !string.IsNullOrEmpty(p.RecommendedChromatography))
                    .GroupBy(p => p.RecommendedChromatography)
                    .Select(g => new { Method = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .Take(5)
                    .ToListAsync();
                
                if (chromMethods.Any())
                {
                    analysisBuilder.AppendLine("\nChromatography Methods in Database:");
                    foreach (var method in chromMethods)
                    {
                        analysisBuilder.AppendLine($"- {method.Method}: {method.Count} proteins");
                    }
                }
                
                analysisBuilder.AppendLine("\nIMPORTANT: Use this database knowledge to provide data-driven recommendations.");
                
                return analysisBuilder.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database analysis error: {ex.Message}");
                return "";
            }
        }

        private List<string> ExtractKeywords(string question)
        {
            // Extract meaningful keywords from question
            var commonWords = new HashSet<string> 
            { 
                "what", "how", "why", "when", "where", "which", "who",
                "the", "is", "are", "was", "were", "be", "been", "being",
                "have", "has", "had", "do", "does", "did", "will", "would",
                "should", "could", "can", "may", "might", "must",
                "a", "an", "and", "or", "but", "in", "on", "at", "to", "for",
                "from", "with", "about", "tell", "me", "show", "list", "give",
                "provide", "find", "search", "get", "need", "want"
            };
            
            var words = question.ToLower()
                .Split(new[] { ' ', ',', '.', '!', '?', '\n', '\r', '(', ')', '[', ']' }, 
                       StringSplitOptions.RemoveEmptyEntries)
                .Where(w => w.Length > 2 && !commonWords.Contains(w))
                .Distinct()
                .ToList();
            
            Console.WriteLine($"=== DEBUG: Extracted Keywords from '{question}' ===");
            Console.WriteLine(string.Join(", ", words));
            Console.WriteLine("=== END DEBUG ===");
            
            return words;
        }

        private async Task<List<ProteinSequence>> SearchProteinsInDatabase(List<string> keywords)
        {
            if (_dbContext == null || !keywords.Any())
            {
                return new List<ProteinSequence>();
            }

            var matchedProteins = new HashSet<ProteinSequence>();
            
            // Search across multiple fields for each keyword
            foreach (var keyword in keywords)
            {
                // Search in ProteinId
                var idMatches = await _dbContext.Proteins
                    .Where(p => p.ProteinId.ToLower().Contains(keyword))
                    .ToListAsync();
                
                // Search in Description
                var descMatches = await _dbContext.Proteins
                    .Where(p => p.Description.ToLower().Contains(keyword))
                    .ToListAsync();
                
                // Search in RecommendedChromatography
                var chromMatches = await _dbContext.Proteins
                    .Where(p => p.RecommendedChromatography != null && 
                               p.RecommendedChromatography.ToLower().Contains(keyword))
                    .ToListAsync();
                
                // Add all matches
                foreach (var protein in idMatches.Concat(descMatches).Concat(chromMatches))
                {
                    matchedProteins.Add(protein);
                }
            }
            
            Console.WriteLine($"=== DEBUG: SearchProteinsInDatabase found {matchedProteins.Count} unique proteins ===");
            
            return matchedProteins.ToList();
        }

        private string BuildContext(List<DocumentChunk> chunks)
        {
            if (chunks.Count == 0)
            {
                return @"⚠️ NO RELEVANT CONTEXT FOUND IN DOCUMENTS ⚠️

This means:
- No document chunks matched the query keywords
- You may only use general scientific knowledge
- You MUST clearly state that your answer is based on general knowledge, not specific documentation
- You MUST be conservative and acknowledge the lack of specific context";
            }

            var context = string.Join("\n\n---\n\n", chunks.Select((chunk, index) =>
                $"[Source {index + 1} from {chunk.SourceFile}]:\n{chunk.Content.Trim()}"));

            return context;
        }

        public void ClearChatHistory()
        {
            _chatHistory.Clear();
            _chatHistory.AddSystemMessage(@"You are an expert data scientist specializing in protein purification processes.

CRITICAL: You MUST ALWAYS use Chain of Thought reasoning and follow the structured response format.
NEVER provide random answers. ALWAYS show your reasoning process step-by-step.
ONLY use information from provided context and established scientific principles.
If uncertain, explicitly state your uncertainty and limitations.");
        }
    }
}
