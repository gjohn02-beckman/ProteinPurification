# Sample Questions & Expected Response Format

This document shows example questions you can ask the Protein Purification Expert AI and the type of responses you should expect.

---

## Example 1: General Chromatography Question

**Q: "What are the main types of chromatography used in protein purification?"**

**Expected Response Format:**

```
Let me analyze this question step-by-step:

**1. Analyze the question:**
You're asking about the primary chromatographic techniques employed in protein purification processes.

**2. Review relevant information:**
[If PDFs loaded] Based on the documents provided, several chromatography methods are discussed...
[If no PDFs] Drawing from general protein purification knowledge...

**3. Apply domain knowledge:**
The main types of chromatography for protein purification are:

- **Ion Exchange Chromatography (IEX)**
  - Separates based on charge
  - Types: Cation exchange (binds positive), Anion exchange (binds negative)
  - Best for: High-resolution separation of charged molecules

- **Size Exclusion Chromatography (SEC/Gel Filtration)**
  - Separates by molecular size/weight
  - No binding required
  - Best for: Buffer exchange, desalting, determining molecular weight

- **Affinity Chromatography**
  - Uses specific binding interactions
  - Examples: His-tag, Protein A/G, GST-tag
  - Best for: High selectivity, single-step purification

- **Hydrophobic Interaction Chromatography (HIC)**
  - Separates based on hydrophobicity
  - Uses high salt to promote binding
  - Best for: Gentle purification of sensitive proteins

**4. Step-by-step reasoning:**
Each method exploits different physical/chemical properties. The choice depends on:
- Target protein characteristics (pI, size, tags, stability)
- Required purity level
- Sample complexity
- Scale of operation

**5. Comprehensive answer:**
For most purification protocols, you'll use a combination of these methods in sequence. A typical workflow might be:
1. Capture step (Affinity or IEX)
2. Intermediate purification (IEX or HIC)
3. Polishing step (SEC)

This multi-step approach achieves >95% purity for most applications.
```

---

## Example 2: Troubleshooting Question

**Q: "Why is my protein yield low and how can I fix it?"**

**Expected Response:**

```
**1. Analyze the question:**
You're experiencing low protein recovery, which is a common purification challenge. Let me break down potential causes and solutions.

**2. Review relevant information:**
[References any troubleshooting guides from your PDFs if loaded]

**3. Apply domain knowledge:**
Low protein yield can result from several factors:

**Potential Causes:**

a) **Protein Loss During Cell Lysis**
   - Incomplete lysis
   - Protein degradation by proteases
   - Protein in insoluble fraction

b) **Binding Issues**
   - Insufficient column capacity
   - Incorrect binding buffer pH/salt
   - Protein doesn't bind to resin

c) **Elution Problems**
   - Inefficient elution conditions
   - Protein irreversibly bound
   - Denaturation during elution

d) **Sample Handling**
   - Proteolytic degradation
   - Aggregation/precipitation
   - Protein sticking to tubes/filters

**4. Step-by-step diagnostic approach:**

Step 1: Check each fraction
- Run SDS-PAGE on: lysate, flow-through, wash, elution
- Identify where protein is lost

Step 2: Optimize lysis
- Add protease inhibitors
- Increase lysis time
- Try different lysis buffers

Step 3: Verify binding
- Check pH (should match protein pI)
- Adjust salt concentration
- Increase column loading time

Step 4: Improve elution
- Use step gradient or linear gradient
- Optimize elution buffer concentration
- Collect more fractions

**5. Practical recommendations:**

Immediate actions:
1. Add protease inhibitor cocktail to all buffers
2. Keep samples on ice at all times
3. Run pilot experiments with smaller volumes
4. Monitor pH throughout the process

For future runs:
- Document all conditions systematically
- Run controls with known proteins
- Consider adding stabilizers (glycerol, DTT)
- Scale column size to sample volume

Expected improvement: 2-5x increase in yield with these optimizations.
```

---

## Example 3: Buffer Selection Question

**Q: "What buffer system should I use for protein purification at pH 7.4?"**

**Expected Response:**

```
**1. Analyze the question:**
You need a suitable buffer system that maintains pH 7.4 during protein purification.

**2. Review relevant information:**
[Cites any buffer tables or protocols from your loaded PDFs]

**3. Apply domain knowledge:**

**Recommended buffers for pH 7.4:**

**Primary Choice: Phosphate Buffer**
- Composition: Sodium/Potassium phosphate
- pKa: 7.2 (excellent for pH 7.4)
- Concentration: 20-50 mM
- Pros: Good buffering capacity, inexpensive
- Cons: Can precipitate with divalent cations, interferes with some assays

**Alternative 1: HEPES**
- Composition: HEPES (free acid + sodium salt)
- pKa: 7.5 (excellent for pH 7.4)
- Concentration: 20-50 mM
- Pros: No metal precipitation, biological compatibility
- Cons: More expensive, UV absorbance at 280nm

**Alternative 2: Tris-HCl**
- pKa: 8.1 (marginal for pH 7.4)
- Concentration: 50-100 mM (higher needed)
- Pros: Very common, cheap, well-studied
- Cons: Temperature-sensitive, less ideal for pH 7.4

**Alternative 3: MOPS**
- pKa: 7.2
- Concentration: 20-50 mM
- Pros: Good for pH 7-7.5 range
- Cons: More expensive than phosphate

**4. Step-by-step reasoning:**

Selection criteria:
1. Match buffer pKa to target pH (±0.5 units)
2. Consider downstream applications
3. Check protein stability in buffer
4. Evaluate cost vs. performance

For pH 7.4, phosphate or HEPES are optimal choices.

**5. Comprehensive answer:**

**Recommended formulation:**

**Phosphate Buffer (pH 7.4):**
- 50 mM Sodium phosphate
- 150 mM NaCl (optional, for ionic strength)
- pH adjusted with HCl/NaOH

**Preparation (1 liter):**
1. Mix 4.26g Na₂HPO₄ and 2.65g NaH₂PO₄
2. Add 8.77g NaCl if needed
3. Dissolve in ~900 mL water
4. Adjust pH to 7.4 with HCl/NaOH
5. Bring to 1L volume
6. Filter sterilize (0.22 μm)

**Storage:**
- Store at 4°C
- Stable for several months
- Check pH before each use

**Practical tips:**
- Always prepare fresh for critical experiments
- Add protease inhibitors just before use
- Consider adding 10% glycerol for protein stability
- Monitor pH during purification (especially after column binding)
```

---

## Example 4: Document-Specific Question (Requires PDFs)

**Q: "What does the loaded document say about column regeneration?"**

**Expected Response:**

```
**1. Analyze the question:**
You're asking for specific information about column regeneration procedures from the loaded documents.

**2. Review relevant information:**

[Source 1 from UserManual.pdf]:
"Column regeneration should be performed after every 5-10 runs or when back pressure increases by 50%. Use the following protocol:
1. Wash with 5 column volumes of 0.5M NaOH
2. Equilibrate with 10 column volumes of storage buffer
3. Store in 20% ethanol at 4°C"

[Source 2 from ProtocolGuide.pdf]:
"For His-tag affinity columns, regeneration involves:
- Strip with 100mM EDTA + 500mM imidazole
- Wash with 1M NaCl
- Re-charge with 100mM NiSO₄
- Equilibrate with binding buffer"

**3. Apply domain knowledge:**
Column regeneration is essential for:
- Removing tightly bound contaminants
- Restoring binding capacity
- Preventing cross-contamination
- Extending column lifetime

**4. Step-by-step reasoning:**
According to the documents:
1. Frequency depends on usage and sample type
2. Different resins require different regeneration methods
3. Harsh conditions (NaOH, EDTA) should be compatible with resin
4. Proper storage prevents degradation

**5. Comprehensive answer:**

Based on your documents:

**General Regeneration Protocol:**
1. Post-run wash: 5 CV of high salt (1M NaCl)
2. Sanitization: 5 CV of 0.5M NaOH (if resin-compatible)
3. Neutralization: 5 CV of water
4. Re-equilibration: 10 CV of binding buffer

**Storage:**
- Short-term (<1 week): Store in binding buffer at 4°C
- Long-term: 20% ethanol at 4°C
- Add 0.02% sodium azide to prevent microbial growth

**Quality Check:**
- Monitor back pressure
- Test binding capacity every 10 runs
- Replace column when capacity drops <70%

The specific documents mention different protocols for different column types, so always refer to the manufacturer's guidelines for your specific resin.
```

---

## Tips for Getting Better Responses

1. **Be Specific**: Instead of "Tell me about chromatography", ask "What's the difference between IEX and HIC?"

2. **Provide Context**: "I'm purifying a 50kDa membrane protein - which method should I use?"

3. **Ask Follow-ups**: "Can you explain that first step in more detail?"

4. **Reference Documents**: "What does the manual say about flow rates?"

5. **Request Comparisons**: "Compare batch vs. FPLC purification methods"

6. **Ask for Troubleshooting**: "My protein precipitates during elution - why?"

---

## Question Categories

### 🔬 Techniques
- Chromatography types and principles
- Protein concentration methods
- Dialysis and buffer exchange
- Protein refolding

### 🛠️ Troubleshooting
- Low yield issues
- Purity problems
- Aggregation and precipitation
- Column performance

### 📋 Protocols
- Buffer preparation
- Column operation
- Sample preparation
- Storage conditions

### ⚖️ Scale-up
- Lab to pilot scale
- Equipment selection
- Process optimization
- Cost considerations

### 🧪 Characterization
- Purity assessment
- Activity assays
- Stability testing
- Quality control

---

**The AI will always provide structured, step-by-step reasoning to help you understand both the answer and the logic behind it!**
