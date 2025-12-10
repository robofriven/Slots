using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public sealed class ReelStrip
{
    private readonly List<Symbol> _symbols;
    public IReadOnlyList<Symbol> Symbols => _symbols.AsReadOnly();

    public int Count => _symbols.Count;

    // Build a ReelStrip from a layout by creating runtime Symbol objects via the factory
    public ReelStrip(ReelStripLayout layout, SymbolFactory factory)
    {
        if (layout == null) throw new System.ArgumentNullException(nameof(layout));
        if (factory == null) throw new System.ArgumentNullException(nameof(factory));

        _symbols = new List<Symbol>(layout.Symbols.Count);
        foreach (var st in layout.Symbols)
        {
            _symbols.Add(factory.Create(st));
        }
    }

    // Build a ReelStrip from an existing list of runtime Symbol objects
    public ReelStrip(IEnumerable<Symbol> symbols)
    {
        if (symbols == null) throw new System.ArgumentNullException(nameof(symbols));
        _symbols = new List<Symbol>(symbols);
        if (_symbols.Count == 0) throw new System.ArgumentException("Symbol list cannot be empty", nameof(symbols));
    }
    public Symbol GetAtIndex(int idx)
    {
        idx %= Count;
        if (idx < 0) idx += Count;
        return _symbols[idx];
    }

    // Indexer for convenient access
    public Symbol this[int idx] => GetAtIndex(idx);

    public Symbol GetAtAngle(float angle)
    {
        // convert angle to index using known spacing
        float degreesPerSlot = 360f / Count;
        int idx = Mathf.FloorToInt(angle / degreesPerSlot);
        return GetAtIndex(idx);
    }

    // public ReelStrip Clone()
    // {
    //     return new ReelStrip(_symbols.Select(s => s.Clone()));
    // }
}
