using System.Collections.Generic;
public struct RuleMatchContext
{
    public IRule sourceRule;                 // Which rule fired
    public List<Symbol> matchedSymbols;      // Exact symbol instances
    public List<int> reelIndices;            // Which reels were involved
    public List<int> resolvedSymbolIndices;  // Absolute indices after geometry
    public int matchCount;                   // How many matched
    public GeometryMask geometry;            // Which geometry was used
}
