using Microsoft.EntityFrameworkCore;
using ProteinPurificationRAG.Data;
using ProteinPurificationRAG.Models;

namespace ProteinPurificationRAG.Services
{
    public class ProteinImportService
    {
        private readonly ProteinDbContext _context;
        private readonly FastaParserService _parser;
        
        public ProteinImportService(ProteinDbContext context)
        {
            _context = context;
            _parser = new FastaParserService();
        }
        
        public async Task<(int added, int skipped)> ImportFastaFileAsync(string filePath)
        {
            var proteins = _parser.ParseFastaFile(filePath);
            
            int added = 0;
            int skipped = 0;
            
            foreach (var protein in proteins)
            {
                var exists = await _context.Proteins
                    .AnyAsync(p => p.SequenceHash == protein.SequenceHash);
                
                if (exists)
                {
                    skipped++;
                    continue;
                }
                
                _context.Proteins.Add(protein);
                added++;
            }
            
            await _context.SaveChangesAsync();
            return (added, skipped);
        }
        
        public async Task<List<ProteinSequence>> SearchProteinsAsync(string query, int limit = 10)
        {
            return await _context.Proteins
                .Where(p => p.ProteinId.Contains(query) || p.Description.Contains(query))
                .Take(limit)
                .ToListAsync();
        }
        
        public async Task<ProteinSequence?> GetProteinByIdAsync(string proteinId)
        {
            return await _context.Proteins
                .FirstOrDefaultAsync(p => p.ProteinId == proteinId);
        }
        
        public async Task<List<ProteinSequence>> GetAllProteinsAsync()
        {
            return await _context.Proteins.ToListAsync();
        }
    }
}
