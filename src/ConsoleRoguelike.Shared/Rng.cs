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
        int rollMinValue = minValue / rollCount;
        int rollMaxValue = maxValue / rollCount;
        int finalValue = 0;
        for (int i = 0; i < rollCount; i++)
        {
            finalValue += _rnd.Next(rollMinValue, rollMaxValue);
        }
        return finalValue;
    }

    public static T WeightedRandom<T>(Dictionary<T, int> elements)
    {
        Random rnd = new Random(Guid.NewGuid().GetHashCode());
        int totalWeight = elements.Values.Sum();
        int cumulative = 0;
        foreach (KeyValuePair<T, int> element in elements)
        {
            cumulative += element.Value;
            int roll = rnd.Next(0, totalWeight + 1);
            if (roll <= cumulative)
            {
                return element.Key;
            }
        }

        throw new Exception($"Could not get rolled randomed element. Max expected Value : {totalWeight}");
    }
}