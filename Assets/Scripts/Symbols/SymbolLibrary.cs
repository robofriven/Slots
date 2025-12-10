using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(fileName = "NewSymbolLibrary", menuName = "SlotMachine/SymbolLibrary")]
public class SymbolLibrary : ScriptableObject
{
    public SymbolData[] symbols;
    private Dictionary<SymbolType, SymbolData> map;
    public void Init()
    {
        this.map = symbols.ToDictionary(s => s.SymbolType, s => s);
    }

    public SymbolData Get(SymbolType type)
    {
        return map[type];
    }
}
