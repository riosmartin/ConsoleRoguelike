namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

public class PassActionTests
{
    [Fact]
    public void GetActionCosts_IsFree()
    {
        Assert.Empty(new PassAction().GetActionCosts(new TestCreature()));
    }

    [Fact]
    public void ConsumesTurn_IsFalseAsItEndsTheTurnItself()
    {
        Assert.False(new PassAction().ConsumesTurn);
    }

    [Fact]
    public void Validate_AlwaysSucceeds()
    {
        Assert.IsType<SuccessfulActionResult>(new PassAction().Validate(new TestCreature(), new TestWorldBuilder().Build()));
    }

    [Fact]
    public void Perform_EndsThePerformerTurn()
    {
        TestCreature character = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(0, 0)).Build();
        character.StartTurn(world, new EventBag());

        new PassAction().Perform(character, world, new EventBag());

        Assert.Equal(TurnState.EndingTurn, character.TurnState);
    }
}
