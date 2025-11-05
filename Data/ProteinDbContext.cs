using Microsoft.EntityFrameworkCore;
using ProteinPurificationRAG.Models;

namespace ProteinPurificationRAG.Data
{
    public class ProteinDbContext : DbContext
    {
        public ProteinDbContext(DbContextOptions<ProteinDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<ProteinSequence> Proteins { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProteinSequence>()
                .HasIndex(p => p.ProteinId);
                
            modelBuilder.Entity<ProteinSequence>()
                .HasIndex(p => p.SequenceHash);
        }
    }
}
