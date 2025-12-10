
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PayoutEvaluator
{
    private readonly List<PayoutRuleSO> _rules;

    public PayoutEvaluator(List<PayoutRuleSO> rules)
    {
        _rules = rules ?? new List<PayoutRuleSO>();
    }

    // ─────────────────────────────────────────────
    // PUBLIC ENTRY POINT
    // ─────────────────────────────────────────────

    public PayoutResult Evaluate(SpinResult spin)
    {
        int total = 0;
        var details = new List<MatchDetail>();

        foreach (var rule in _rules)
        {
            if (rule == null)
                continue;

            if (TryApplyRule(spin, rule, out var detail))
            {
                total += detail.payout;
                details.Add(detail);
            }
        }

        return new PayoutResult
        {
            totalPayout = total,
            matches = details
        };
    }

    // ─────────────────────────────────────────────
    // RULE APPLICATION
    // ─────────────────────────────────────────────

    private bool TryApplyRule(
        SpinResult spin,
        PayoutRuleSO rule,
        out MatchDetail detail)
    {
        var matchedSymbols = new List<MatchedSymbol>();

        int hits = CountHits(spin, rule, matchedSymbols);

        // ✅ MIN MATCH GATING
        if (hits < rule.minMatches)
        {
            detail = default;
            return false;
        }

        int payout = CalculatePayout(rule, hits);

        if (payout <= 0)
        {
            detail = default;
            return false;
        }

        detail = new MatchDetail
        {
            rule = rule,
            hits = hits,
            payout = payout,
            matchedSymbols = matchedSymbols
        };

        return true;
    }

    // ─────────────────────────────────────────────
    // MATCH COUNTING (OFFSET-BASED)
    // ─────────────────────────────────────────────

    private int CountHits(
        SpinResult spin,
        PayoutRuleSO rule,
        List<MatchedSymbol> matched)
    {
        int count = 0;

        // ✅ POSITIONAL PAYLINE MODE
        if (rule.positionsToCheck != null && rule.positionsToCheck.Count > 0)
        {
            foreach (var pos in rule.positionsToCheck)
            {
                var rr = spin.reelResults
                    .FirstOrDefault(r => r.reelId == pos.reelIndex);

                if (rr == null)
                    continue;

                if (TryMatchAtOffset(rr, pos.rowIndex, rule, out var matchedSymbol))
                {
                    count++;
                    matched.Add(matchedSymbol);
                }
            }

            return count;
        }

        // ✅ ANYWHERE MODE
        foreach (var rr in spin.reelResults)
        {
            if (TryMatchAtOffset(rr, 0, rule, out var matchedSymbol))
            {
                count++;
                matched.Add(matchedSymbol);
            }
        }

        return count;
    }

    // ─────────────────────────────────────────────
    // OFFSET MATCHING
    // ─────────────────────────────────────────────

    private bool TryMatchAtOffset(
        ReelResult rr,
        int offset,
        PayoutRuleSO rule,
        out MatchedSymbol matched)
    {
        var symbol = GetSymbolAtOffset(rr, offset, out int actualIndex);

        bool isMatch = rule.matchType switch
        {
            MatchType.BySymbolType => symbol.Type == rule.targetType,
            MatchType.ByCategory  => symbol.Category == rule.targetCategory,
            MatchType.Any         => true,
            _                     => false
        };

        if (!isMatch)
        {
            matched = default;
            return false;
        }

        matched = new MatchedSymbol
        {
            reelIndex  = rr.reelId,
            stripIndex = actualIndex,
            symbol     = symbol
        };

        return true;
    }

    private Symbol GetSymbolAtOffset(ReelResult rr, int offset, out int actualIndex)
    {
        int baseIndex = rr.symbolIndex;
        int count = rr.reelModel.strip.Count;

        actualIndex = baseIndex + offset;
        actualIndex = ((actualIndex % count) + count) % count;

        return rr.reelModel.strip[actualIndex];
    }

    // ─────────────────────────────────────────────
    // PAYOUT CALCULATION
    // ─────────────────────────────────────────────

    private int CalculatePayout(PayoutRuleSO rule, int hits)
    {
        switch (rule.payoutStyle)
        {
            case PayoutStyle.Flat:
                return rule.baseMultiplier;

            case PayoutStyle.Tiered:
                if (rule.tierPayouts == null || rule.tierPayouts.Length == 0)
                    return 0;

                int idx = Mathf.Clamp(hits, 0, rule.tierPayouts.Length - 1);
                return rule.tierPayouts[idx] * rule.baseMultiplier;

            case PayoutStyle.Progressive:
                return hits * rule.baseMultiplier;

            default:
                return 0;
        }
    }
}

//
// ─────────────────────────────────────────────
// RESULT TYPES
// ─────────────────────────────────────────────
//

public struct PayoutResult
{
    public int totalPayout;
    public List<MatchDetail> matches;

    public override string ToString()
    {
        return $"TotalPayout={totalPayout}, Matches={matches?.Count ?? 0}";
    }
}

public struct MatchDetail
{
    public PayoutRuleSO rule;
    public int hits;
    public int payout;
    public List<MatchedSymbol> matchedSymbols;

    public override string ToString()
    {
        return $"{rule.ruleName} | hits={hits} | payout={payout}";
    }
}

public struct MatchedSymbol
{
    public int reelIndex;
    public int stripIndex;
    public Symbol symbol;
}
