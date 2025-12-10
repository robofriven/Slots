using UnityEngine;
using System.Collections.Generic;

public enum SymbolType
{
    Cherry,
    Lemon,
    Orange,
    Plum,
    Bell,
    Star,
    Seven,
    Blank
}

public enum SymbolRarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
}

public enum SymbolCategory
{
    All,
    Fruit,
    Special,
    Wild
}
[CreateAssetMenu(fileName = "NewSymbol", menuName = "SlotMachine/Symbol")]
public class SymbolData : ScriptableObject
{
    [SerializeField] private SymbolType symbolType;
    public SymbolType SymbolType => symbolType;
    [SerializeField] private SymbolRarity rarity;
    public SymbolRarity Rarity => rarity;
    [SerializeField] private SymbolCategory category;
    public SymbolCategory Category => category;
    [SerializeField] private int coinPayout;
    public int CoinPayout => coinPayout;
    [SerializeField] private int scorePayout;
    public int ScorePayout => scorePayout;
    [SerializeField] private Texture2D symbolTexture;
    public Texture2D SymbolTexture => symbolTexture;
    [SerializeField] private int payoutModifier = 1;
    public int PayoutModifier => payoutModifier;
}