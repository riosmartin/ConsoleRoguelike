namespace ConsoleRoguelike.GameRules.Tests;

public class TurnQueueTests
{
    private readonly Character _first = new TestCreature("First");
    private readonly Character _second = new TestCreature("Second");
    private readonly Character _third = new TestCreature("Third");

    [Fact]
    public void DefaultConstructor_CreatesEmptyQueue()
    {
        TurnQueue queue = new TurnQueue();

        Assert.Empty(queue.Characters);
        Assert.Equal(0, queue.CurrentIndex);
    }

    [Fact]
    public void Constructor_CopiesCharactersAndIndex()
    {
        List<Character> characters = new List<Character> { _first, _second };

        TurnQueue queue = new TurnQueue(characters, 1);
        characters.Add(_third);

        Assert.Equal(new[] { _first, _second }, queue.Characters);
        Assert.Equal(1, queue.CurrentIndex);
        Assert.Same(_second, queue.Current);
    }

    [Fact]
    public void Advance_MovesToNextCharacter()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second, _third }, 0);

        queue.Advance();

        Assert.Same(_second, queue.Current);
    }

    [Fact]
    public void Advance_FromLastCharacter_WrapsToFirst()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second }, 1);

        queue.Advance();

        Assert.Equal(0, queue.CurrentIndex);
        Assert.Same(_first, queue.Current);
    }

    [Fact]
    public void SetCharacters_ReplacesCharactersAndResetsIndex()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second }, 1);

        queue.SetCharacters(new List<Character> { _third });

        Assert.Equal(new[] { _third }, queue.Characters);
        Assert.Equal(0, queue.CurrentIndex);
    }

    [Fact]
    public void AddCharacter_AppendsToTheEnd()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first }, 0);

        queue.AddCharacter(_second);

        Assert.Equal(new[] { _first, _second }, queue.Characters);
        Assert.Same(_first, queue.Current);
    }

    [Fact]
    public void RemoveCharacter_BeforeCurrent_KeepsTheCurrentCharacter()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second, _third }, 2);

        queue.RemoveCharacter(_first);

        Assert.Equal(1, queue.CurrentIndex);
        Assert.Same(_third, queue.Current);
    }

    [Fact]
    public void RemoveCharacter_AfterCurrent_KeepsTheCurrentCharacter()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second, _third }, 0);

        queue.RemoveCharacter(_third);

        Assert.Equal(0, queue.CurrentIndex);
        Assert.Same(_first, queue.Current);
        Assert.Equal(new[] { _first, _second }, queue.Characters);
    }

    [Fact]
    public void RemoveCharacter_Current_MakesTheFollowingCharacterCurrent()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second, _third }, 1);

        queue.RemoveCharacter(_second);

        Assert.Equal(1, queue.CurrentIndex);
        Assert.Same(_third, queue.Current);
    }

    [Fact]
    public void RemoveCharacter_NotInTheQueue_ChangesNothing()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second }, 1);

        queue.RemoveCharacter(_third);

        Assert.Equal(new[] { _first, _second }, queue.Characters);
        Assert.Same(_second, queue.Current);
    }

    [Fact]
    public void Advance_ToTheNextCharacter_DoesNotStartANewRound()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second }, 0);

        Assert.False(queue.Advance());
    }

    [Fact]
    public void Advance_WrappingToTheFirstCharacter_StartsANewRound()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second }, 1);

        Assert.True(queue.Advance());
    }

    [Fact]
    public void Advance_SingleCharacter_StartsANewRoundEveryTime()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first }, 0);

        Assert.True(queue.Advance());
        Assert.True(queue.Advance());
        Assert.Same(_first, queue.Current);
    }

    [Fact]
    public void Advance_AfterRemovingTheCurrentCharacter_GivesTheTurnToItsFollower()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second, _third }, 0);
        queue.RemoveCharacter(_first);

        bool newRound = queue.Advance();

        Assert.Same(_second, queue.Current);
        Assert.False(newRound);
    }

    [Fact]
    public void Advance_AfterRemovingTheCurrentLastCharacter_WrapsToTheFirstAndStartsANewRound()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second, _third }, 2);
        queue.RemoveCharacter(_third);

        bool newRound = queue.Advance();

        Assert.Same(_first, queue.Current);
        Assert.True(newRound);
    }

    [Fact]
    public void Advance_AfterRemovingTheCurrentCharacter_OnlySkipsOneMove()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second, _third }, 0);
        queue.RemoveCharacter(_first);
        queue.Advance();

        queue.Advance();

        Assert.Same(_third, queue.Current);
    }

    [Fact]
    public void Advance_AfterRemovingTheCurrentAndAnEarlierCharacter_GivesTheTurnToTheFollower()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second, _third }, 1);
        queue.RemoveCharacter(_second);
        queue.RemoveCharacter(_first);

        queue.Advance();

        Assert.Same(_third, queue.Current);
    }

    [Fact]
    public void SetCharacters_ClearsAPendingRemoval()
    {
        TurnQueue queue = new TurnQueue(new List<Character> { _first, _second }, 0);
        queue.RemoveCharacter(_first);

        queue.SetCharacters(new List<Character> { _first, _second, _third });
        queue.Advance();

        Assert.Same(_second, queue.Current);
    }
}
