using System.Security.Cryptography;
using System.Text;
using ProteinPurificationRAG.Models;

namespace ProteinPurificationRAG.Services
{
    public class FastaParserService
    {
        public List<ProteinSequence> ParseFastaFile(string filePath)
        {
            var proteins = new List<ProteinSequence>();
            ProteinSequence? currentProtein = null;
            
            foreach (var line in File.ReadLines(filePath))
            {
                var trimmedLine = line.Trim();
                
                if (string.IsNullOrWhiteSpace(trimmedLine))
                    continue;
                    
                if (trimmedLine.StartsWith(">"))
                {
                    if (currentProtein != null)
                    {
                        FinalizeProtein(currentProtein);
                        proteins.Add(currentProtein);
                    }
                    
                    var headerParts = trimmedLine.Substring(1).Split(new[] { ' ' }, 2);
                    currentProtein = new ProteinSequence
                    {
                        ProteinId = headerParts[0],
                        Description = headerParts.Length > 1 ? headerParts[1] : string.Empty,
                        Sequence = string.Empty
                    };
                }
                else if (currentProtein != null)
                {
                    currentProtein.Sequence += trimmedLine.Replace(" ", "").ToUpper();
                }
            }
            
            if (currentProtein != null)
            {
                FinalizeProtein(currentProtein);
                proteins.Add(currentProtein);
            }
            
            return proteins;
        }
        
        private void FinalizeProtein(ProteinSequence protein)
        {
            protein.SequenceLength = protein.Sequence.Length;
            protein.SequenceHash = ComputeHash(protein.Sequence);
            protein.MolecularWeight = CalculateMolecularWeight(protein.Sequence);
            protein.IsoelectricPoint = EstimateIsoelectricPoint(protein.Sequence);
            protein.Hydrophobicity = CalculateHydrophobicity(protein.Sequence);
            SetPurificationRecommendations(protein);
        }
        
        private string ComputeHash(string input)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(bytes);
        }
        
        private double CalculateMolecularWeight(string sequence)
        {
            var weights = new Dictionary<char, double>
            {
                {'A', 89.1}, {'R', 174.2}, {'N', 132.1}, {'D', 133.1},
                {'C', 121.2}, {'E', 147.1}, {'Q', 146.2}, {'G', 75.1},
                {'H', 155.2}, {'I', 131.2}, {'L', 131.2}, {'K', 146.2},
                {'M', 149.2}, {'F', 165.2}, {'P', 115.1}, {'S', 105.1},
                {'T', 119.1}, {'W', 204.2}, {'Y', 181.2}, {'V', 117.1}
            };
            
            double totalWeight = 0;
            foreach (char aa in sequence)
            {
                if (weights.ContainsKey(aa))
                    totalWeight += weights[aa];
            }
            
            totalWeight -= (sequence.Length - 1) * 18.015;
            return totalWeight;
        }
        
        private double? EstimateIsoelectricPoint(string sequence)
        {
            int positiveCount = sequence.Count(c => c == 'K' || c == 'R' || c == 'H');
            int negativeCount = sequence.Count(c => c == 'D' || c == 'E');
            
            if (positiveCount > negativeCount * 1.5)
                return 9.0;
            else if (negativeCount > positiveCount * 1.5)
                return 5.0;
            else
                return 7.0;
        }
        
        private double CalculateHydrophobicity(string sequence)
        {
            var hydrophobicity = new Dictionary<char, double>
            {
                {'A', 1.8}, {'R', -4.5}, {'N', -3.5}, {'D', -3.5},
                {'C', 2.5}, {'E', -3.5}, {'Q', -3.5}, {'G', -0.4},
                {'H', -3.2}, {'I', 4.5}, {'L', 3.8}, {'K', -3.9},
                {'M', 1.9}, {'F', 2.8}, {'P', -1.6}, {'S', -0.8},
                {'T', -0.7}, {'W', -0.9}, {'Y', -1.3}, {'V', 4.2}
            };
            
            double sum = 0;
            int count = 0;
            foreach (char aa in sequence)
            {
                if (hydrophobicity.ContainsKey(aa))
                {
                    sum += hydrophobicity[aa];
                    count++;
                }
            }
            
            return count > 0 ? sum / count : 0;
        }
        
        private void SetPurificationRecommendations(ProteinSequence protein)
        {
            var methods = new List<string>();
            
            if (protein.IsoelectricPoint.HasValue)
            {
                if (protein.IsoelectricPoint > 8.0)
                    methods.Add("Cation Exchange (pH 6-7)");
                else if (protein.IsoelectricPoint < 6.0)
                    methods.Add("Anion Exchange (pH 8-9)");
            }
            
            if (protein.Hydrophobicity.HasValue)
            {
                if (protein.Hydrophobicity > 1.0)
                    methods.Add("Hydrophobic Interaction Chromatography");
                else if (protein.Hydrophobicity < -1.0)
                    methods.Add("Reverse Phase Chromatography");
            }
            
            methods.Add("Size Exclusion (final polishing)");
            protein.RecommendedChromatography = string.Join(" → ", methods);
            
            if (protein.IsoelectricPoint.HasValue)
            {
                double pI = protein.IsoelectricPoint.Value;
                protein.OptimalPHRange = $"pH {pI - 1.5:F1} - {pI + 1.5:F1}";
            }
        }
    }
}
