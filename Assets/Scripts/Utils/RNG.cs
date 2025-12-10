using UnityEngine;
using static Logger;
public class RandomGenerator
{
    private readonly System.Random random;

    public RandomGenerator(int seed)
    {
        random = new System.Random(seed);
    }

    public float NextFloat(float minValue, float maxValue)
    {
        return (float)(minValue + (random.NextDouble() * (maxValue - minValue)));
    }

    public float NextFloat(Vector2 range)
    {
        return NextFloat(range.x, range.y);
    }

    public int NextInt(int minValue, int maxValue)
    {
        return random.Next(minValue, maxValue);
    }
}
