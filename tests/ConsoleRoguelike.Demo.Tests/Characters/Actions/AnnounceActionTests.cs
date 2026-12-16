namespace ConsoleRoguelike.Demo.Tests.Characters.Actions;

public class AnnounceActionTests
{
    [Fact]
    public void Perform_RemembersTheLineTellsWhoHeardItAndEndsTheTurn()
    {
        TownCrier crier = new TownCrier(Guid.NewGuid(), "Tobias");
        Hero hero = TestCharacters.CreateHero();
        World world = new TestWorldBuilder().WithInhabitant(crier, new Point(5, 5)).WithInhabitant(hero, new Point(6, 5)).Build();
        EventBag eventBag = new EventBag();
        crier.StartTurn(world, eventBag);
        AnnounceAction action = new AnnounceAction(CrierAnnouncement.WipeYourBoots, new List<PlayerCharacter> { hero });

        Assert.IsType<SuccessfulActionResult>(action.Validate(crier, world));
        Assert.True(action.ConsumesTurn);
        crier.PerformAction(action, world, eventBag);

        Assert.Equal(CrierAnnouncement.WipeYourBoots, crier.LastAnnouncement);
        Assert.Equal(world.CurrentRound, crier.LastAnnouncementRound);
        Assert.Equal(new[] { hero }, Assert.Single(eventBag.Events.OfType<CharacterAnnouncedEvent>()).Listeners);
        Assert.NotEqual(TurnState.PlayingTurn, crier.TurnState);
        Assert.IsType<InvalidPerformerResult>(action.Validate(hero, world));
    }
}
