
public class SymbolFactory
{
    SymbolLibrary symbolLibrary;
    
    public SymbolFactory(SymbolLibrary library)
    {
        this.symbolLibrary = library;
    }
    public Symbol Create(SymbolType type)
    {
        SymbolData data = symbolLibrary.Get(type);
        return new Symbol(data);
    }
}
