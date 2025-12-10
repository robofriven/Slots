using UnityEngine;
using System.Collections.Generic;

public enum MatchType {
    BySymbolType,
    ByCategory,
    Any
}

public enum PayoutStyle {
    Flat,
    Tiered,
    Progressive
}

[System.Serializable]
public struct BoardPosition {
    public int reelIndex;
    public int rowIndex;

    public BoardPosition(int reel, int row) {
        reelIndex = reel;
        rowIndex = row;
    }
}

[CreateAssetMenu(menuName = "SlotMachine/Payout Rule")]
public class PayoutRuleSO : ScriptableObject {
    public string ruleName;

    public List<BoardPosition> positionsToCheck;

    public MatchType matchType;
    public int minMatches;
    public SymbolType targetType;
    public SymbolCategory targetCategory;

    public PayoutStyle payoutStyle; // Enum: Flat, Tiered, Progressive, etc.
    public int[] tierPayouts; // Based on how many symbols matched

    public int baseMultiplier = 1;
}
