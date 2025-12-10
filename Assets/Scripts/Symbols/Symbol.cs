using UnityEngine;
public class Symbol
{
    public SymbolType Type { get; private set; }
    public SymbolRarity Rarity { get; private set; }
    public SymbolCategory Category { get; private set; }

    public int CoinPayout { get; private set; }
    public int ScorePayout { get; private set; }

    public Texture2D Texture { get; private set; }
    public int PayoutModifier { get; private set; }

    // You can add a list later for runtime modifiers if needed.
    // public List<ISymbolModifier> Modifiers { get; } = new();

    public Symbol(SymbolData data)
    {
        // Initialize runtime values from SO
        Type = data.SymbolType;
        Rarity = data.Rarity;
        Category = data.Category;

        CoinPayout = data.CoinPayout;
        ScorePayout = data.ScorePayout;

        Texture = data.SymbolTexture;

        PayoutModifier = data.PayoutModifier;
    }

    // --- Runtime Modifications -------------------------------------------

    public void SetCategory(SymbolCategory newCategory)
    {
        Category = newCategory;
    }

    public void SetRarity(SymbolRarity newRarity)
    {
        Rarity = newRarity;
    }

    public void ApplyPayoutMultiplier(float multiplier)
    {
        CoinPayout = (int)(CoinPayout * multiplier);
        ScorePayout = (int)(ScorePayout * multiplier);
    }

    public void AddToCoinPayout(int amount)
    {
        CoinPayout += amount;
    }

    public void AddToScorePayout(int amount)
    {
        ScorePayout += amount;
    }

    public override string ToString()
    {
        return $"{Type} ({Rarity}, {Category}) — Coin:{CoinPayout}, Score:{ScorePayout}";
    }
}
