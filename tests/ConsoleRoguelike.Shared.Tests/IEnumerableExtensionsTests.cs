using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Shared.Tests;

public class IEnumerableExtensionsTests
{
    [Fact]
    public void Random_SingleElement_ReturnsIt()
    {
        Assert.Equal(42, new[] { 42 }.Random());
    }

    [Fact]
    public void Random_ReturnsOnlyElementsOfTheSequence()
    {
        int[] elements = { 1, 2, 3 };

        for (int i = 0; i < 100; i++)
        {
            Assert.Contains(elements.Random(), elements);
        }
    }

    [Fact]
    public void Random_EventuallyReturnsEveryElement()
    {
        int[] elements = { 1, 2, 3, 4 };
        HashSet<int> results = new HashSet<int>();

        for (int i = 0; i < 1000 && results.Count < elements.Length; i++)
        {
            results.Add(elements.Random());
        }

        Assert.Equal(elements.Length, results.Count);
    }

    [Fact]
    public void Random_EmptySequence_ThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => Array.Empty<int>().Random());
    }
}
