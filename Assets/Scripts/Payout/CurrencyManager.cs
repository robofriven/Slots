using UnityEngine;

public class CurrencyManager 
{
    public int coins { get; private set; }
    public int score { get; private set; }

    public void Init(int initialCoins, int initialScore)
    {
        coins = initialCoins;
        score = initialScore;
    }

    public int AddCoins(int amount)
    {
        coins += amount;
        return coins;
    }
    public int AddScore(int amount)
    {
        score += amount;
        return score;
    }

    public int SubtractScore(int amount)
    {
        score -= amount;
        return score;
    }

    public int SubtractCoins(int amount)
    {
        coins -= amount;
        return coins;
    }

    public bool HasEnoughCoins(int amount)
    {
        return coins >= amount;
    }
}