using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProteinPurificationRAG.Models
{
    [Table("Proteins")]
    public class ProteinSequence
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(255)]
        public string ProteinId { get; set; } = string.Empty;
        
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public string Sequence { get; set; } = string.Empty;
        
        public int SequenceLength { get; set; }
        
        public double? MolecularWeight { get; set; }
        
        public double? IsoelectricPoint { get; set; }
        
        public double? Hydrophobicity { get; set; }
        
        public string? SequenceHash { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Calculated properties for purification recommendations
        public string? RecommendedChromatography { get; set; }
        public string? OptimalPHRange { get; set; }
    }
}
