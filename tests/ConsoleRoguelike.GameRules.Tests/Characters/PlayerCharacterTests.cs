namespace ConsoleRoguelike.GameRules.Tests.Characters;

public class PlayerCharacterTests
{
    private readonly TestPlayer _player = new TestPlayer();
    private readonly World _world = new TestWorldBuilder().Build();

    [Fact]
    public void GetAction_NothingQueued_ReturnsNull()
    {
        Assert.Null(_player.GetAction(_world));
    }

    [Fact]
    public void GetAction_ReturnsTheQueuedActionOnlyOnce()
    {
        PassAction action = new PassAction();
        _player.SetNextAction(action);

        Assert.Same(action, _player.GetAction(_world));
        Assert.Null(_player.GetAction(_world));
    }

    [Fact]
    public void SetNextAction_ReplacesAPreviouslyQueuedAction()
    {
        _player.SetNextAction(new PassAction());
        WalkAction walk = new WalkAction(new Point(1, 0));

        _player.SetNextAction(walk);

        Assert.Same(walk, _player.GetAction(_world));
    }

    [Fact]
    public void Player_HasNoConversation()
    {
        Assert.Null(_player.Conversation);
    }

    [Fact]
    public void Die_EmitsItsOwnEventAfterTheCharacterOne()
    {
        TestPlayer player = new TestPlayer();
        World world = new TestWorldBuilder().WithHero(player, new Point(1, 1)).Build();
        EventBag eventBag = new EventBag();

        player.Die(world, eventBag);

        Assert.True(world.IsHeroDead);
        Assert.False(world.CurrentMap.InhabitantExists(player));
        Assert.Collection(eventBag.Events.TakeLast(2),
                          x => Assert.Same(player, Assert.IsType<CharacterDiedEvent>(x).Character),
                          x => Assert.Same(player, Assert.IsType<PlayerCharacterDiedEvent>(x).Character));
    }
}
