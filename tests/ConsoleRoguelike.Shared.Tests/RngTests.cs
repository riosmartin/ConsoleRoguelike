using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Shared.Tests;

public class RngTests
{
    private const int Iterations = 5000;

    [Fact]
    public void Int_ReturnsValuesWithinInclusiveBounds()
    {
        HashSet<int> results = new HashSet<int>();

        for (int i = 0; i < Iterations; i++)
        {
            int value = Rng.Int(3, 7);
            Assert.InRange(value, 3, 7);
            results.Add(value);
        }

        Assert.Equal(new[] { 3, 4, 5, 6, 7 }, results.OrderBy(x => x));
    }

    [Fact]
    public void Int_SameMinAndMax_ReturnsThatValue()
    {
        Assert.Equal(5, Rng.Int(5, 5));
    }

    [Theory]
    [InlineData(10, 20, 3)]
    [InlineData(0, 7, 4)]
    [InlineData(-5, 5, 3)]
    [InlineData(1, 2, 5)]
    [InlineData(7, 7, 2)]
    public void IntWithRolls_ReturnsEveryValueWithinInclusiveBounds(int minValue, int maxValue, int rollCount)
    {
        HashSet<int> results = new HashSet<int>();

        for (int i = 0; i < Iterations; i++)
        {
            int value = Rng.Int(minValue, maxValue, rollCount);
            Assert.InRange(value, minValue, maxValue);
            results.Add(value);
        }

        Assert.Contains(minValue, results);
        Assert.Contains(maxValue, results);
    }

    [Fact]
    public void IntWithRolls_SingleRoll_ReturnsValuesWithinBounds()
    {
        for (int i = 0; i < Iterations; i++)
        {
            Assert.InRange(Rng.Int(2, 4, 1), 2, 4);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void IntWithRolls_NonPositiveRollCount_ThrowsArgumentException(int rollCount)
    {
        Assert.Throws<ArgumentException>(() => Rng.Int(1, 10, rollCount));
    }

    [Fact]
    public void IntWithRolls_MinHigherThanMax_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Rng.Int(10, 1, 2));
    }

    [Fact]
    public void Bool_ReturnsBothValues()
    {
        HashSet<bool> results = new HashSet<bool>();

        for (int i = 0; i < Iterations && results.Count < 2; i++)
        {
            results.Add(Rng.Bool());
        }

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void Float_ReturnsValuesWithinRange()
    {
        for (int i = 0; i < Iterations; i++)
        {
            double value = Rng.Float(1.5f, 2.5f);
            Assert.InRange(value, 1.5, 2.5);
        }
    }

    [Fact]
    public void WeightedRandom_SingleElement_AlwaysReturnsIt()
    {
        Dictionary<string, int> elements = new Dictionary<string, int> { { "only", 3 } };

        for (int i = 0; i < 100; i++)
        {
            Assert.Equal("only", Rng.WeightedRandom(elements));
        }
    }

    [Fact]
    public void WeightedRandom_NeverReturnsZeroWeightElements()
    {
        Dictionary<string, int> elements = new Dictionary<string, int> { { "never", 0 }, { "always", 1 }, { "neverEither", 0 } };

        for (int i = 0; i < Iterations; i++)
        {
            Assert.Equal("always", Rng.WeightedRandom(elements));
        }
    }

    [Fact]
    public void WeightedRandom_ReturnsElementsProportionallyToTheirWeights()
    {
        const int samples = 100000;
        Dictionary<string, int> elements = new Dictionary<string, int> { { "a", 700 }, { "b", 250 }, { "c", 50 } };
        Dictionary<string, int> counts = elements.Keys.ToDictionary(x => x, x => 0);

        for (int i = 0; i < samples; i++)
        {
            counts[Rng.WeightedRandom(elements)]++;
        }

        Assert.InRange(counts["a"] / (double)samples, 0.68, 0.72);
        Assert.InRange(counts["b"] / (double)samples, 0.23, 0.27);
        Assert.InRange(counts["c"] / (double)samples, 0.04, 0.06);
    }

    [Fact]
    public void WeightedRandom_NegativeWeight_ThrowsArgumentException()
    {
        Dictionary<string, int> elements = new Dictionary<string, int> { { "a", 5 }, { "b", -1 } };

        Assert.Throws<ArgumentException>(() => Rng.WeightedRandom(elements));
    }

    [Fact]
    public void WeightedRandom_ZeroTotalWeight_ThrowsArgumentException()
    {
        Dictionary<string, int> elements = new Dictionary<string, int> { { "a", 0 }, { "b", 0 } };

        Assert.Throws<ArgumentException>(() => Rng.WeightedRandom(elements));
    }

    [Fact]
    public void WeightedRandom_NoElements_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Rng.WeightedRandom(new Dictionary<string, int>()));
    }
}
