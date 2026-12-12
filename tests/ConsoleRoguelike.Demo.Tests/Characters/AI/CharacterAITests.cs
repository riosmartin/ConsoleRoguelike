namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

public class CharacterAITests
{
    private readonly TestCreature _performer = new TestCreature();
    private readonly World _world = new TestWorldBuilder().Build();

    [Fact]
    public void GetAction_ReturnsTheFirstActionAndDoesNotAskTheRest()
    {
        WalkAction action = new WalkAction(new Point(1, 0));
        TestAIBehavior idle = new TestAIBehavior(null);
        TestAIBehavior active = new TestAIBehavior(action);
        TestAIBehavior last = new TestAIBehavior(new PassAction());

        Assert.Same(action, new CharacterAI(idle, active, last).GetAction(_performer, _world));
        Assert.Equal(1, idle.GetActionCalls);
        Assert.Equal(0, last.GetActionCalls);
    }

    [Fact]
    public void GetAction_NothingToDo_Passes()
    {
        Assert.IsType<PassAction>(new CharacterAI(new TestAIBehavior(null)).GetAction(_performer, _world));
        Assert.IsType<PassAction>(new CharacterAI().GetAction(_performer, _world));
    }

    [Fact]
    public void OnPlayerLeftMap_TellsEveryBehavior()
    {
        TestAIBehavior first = new TestAIBehavior(new PassAction());
        TestAIBehavior second = new TestAIBehavior(null);

        new CharacterAI(first, second).OnPlayerLeftMap();

        Assert.Equal(1, first.PlayerLeftMapCalls);
        Assert.Equal(1, second.PlayerLeftMapCalls);
    }

    [Fact]
    public void Constructors_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new CharacterAI(null));
        Assert.Throws<ArgumentNullException>(() => new CharacterDetector(null));
        Assert.Throws<ArgumentNullException>(() => new DetectionRule(null));
        Assert.Throws<ArgumentNullException>(() => new AttackBehavior(null));
        Assert.Throws<ArgumentNullException>(() => new FleeBehavior(null));
        Assert.Throws<ArgumentNullException>(() => new RoamBehavior(null));
        Assert.Throws<ArgumentNullException>(() => new WanderBehavior(null, 10));
    }
}
