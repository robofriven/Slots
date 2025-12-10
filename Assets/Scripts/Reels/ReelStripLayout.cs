
using System.Collections.Generic;
using System.Linq;

public sealed class ReelStripLayout
{
    public IReadOnlyList<SymbolType> Symbols { get; }

    public ReelStripLayout(IEnumerable<SymbolType> symbols)
    {
        // Copy to private list so nobody can mutate the original reference,
        // then expose it as read-only.
        Symbols = symbols.ToList().AsReadOnly();
    }

    public ReelStripLayout()
    {
        // Default 20-slot reel layout
        var reel = Enumerable.Repeat(SymbolType.Blank, 20).ToList();

        reel[2] = SymbolType.Cherry;
        reel[3] = SymbolType.Lemon;
        reel[5] = SymbolType.Lemon;
        reel[8] = SymbolType.Cherry;
        reel[10] = SymbolType.Plum;
        reel[13] = SymbolType.Orange;
        reel[14] = SymbolType.Lemon;
        reel[16] = SymbolType.Cherry;
        reel[18] = SymbolType.Seven;
        reel[19] = SymbolType.Lemon;

        Symbols = reel.AsReadOnly();
    }

    // public ReelStripLayout()
    // {
    //     // Default 20-slot reel layout
    //     var reel = Enumerable.Repeat(SymbolType.Cherry, 20).ToList();

    //     Symbols = reel.AsReadOnly();        
    // }
}

