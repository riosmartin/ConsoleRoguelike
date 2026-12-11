namespace ConsoleRoguelike.Shared;

public static class Rng
{
    private static readonly Random _rnd = new Random();
    public static int Int(int minValue, int maxValue)
    {
        return _rnd.Next(minValue, maxValue + 1);
    }

    public static bool Bool()
    {
        return _rnd.NextDouble() >= 0.5;
    }

    public static double Float(float minValue, float maxValue)
    {
        double range = (double)maxValue - (double)minValue;
        double sample = _rnd.NextDouble();
        double scaled = (sample * range) + minValue;
        return (float)scaled;
    }

    public static int Int(int minValue, int maxValue, int rollCount)
    {
        if (rollCount <= 0)
            throw new ArgumentException("rollCount must be higher than 0");

        if (minValue > maxValue)
            throw new ArgumentException("minValue can't be higher than maxValue");

        //The bounds are split between the rolls, distributing the division remainders
        //so the sum of every roll's bounds matches exactly [minValue, maxValue].
        int rollMinValue = FloorDivide(minValue, rollCount);
        int rollMaxValue = FloorDivide(maxValue, rollCount);
        int minRemainder = minValue - rollMinValue * rollCount;
        int maxRemainder = maxValue - rollMaxValue * rollCount;
        int finalValue = 0;
        for (int i = 0; i < rollCount; i++)
        {
            int rollMin = rollMinValue + (i < minRemainder ? 1 : 0);
            int rollMax = rollMaxValue + (i < maxRemainder ? 1 : 0);
            finalValue += _rnd.Next(rollMin, rollMax + 1);
        }
        return finalValue;
    }

    private static int FloorDivide(int dividend, int divisor)
    {
        return (int)Math.Floor((double)dividend / divisor);
    }

    public static T WeightedRandom<T>(Dictionary<T, int> elements)
    {
        if (elements.Values.Any(x => x < 0))
            throw new ArgumentException("Weights can't be negative");

        int totalWeight = elements.Values.Sum();

        if (totalWeight <= 0)
            throw new ArgumentException("The total weight must be higher than 0");

        int roll = _rnd.Next(0, totalWeight);
        int cumulative = 0;
        foreach (KeyValuePair<T, int> element in elements)
        {
            cumulative += element.Value;
            if (roll < cumulative)
            {
                return element.Key;
            }
        }

        throw new Exception($"Could not get rolled randomed element. Max expected Value : {totalWeight}");
    }
}