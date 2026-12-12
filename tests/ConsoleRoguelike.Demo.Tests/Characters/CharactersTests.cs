namespace ConsoleRoguelike.Demo.Tests.Characters;

/// <summary>
/// Covers the peaceful Demo characters while nobody attacks them: <see cref="Hero"/>, <see cref="Citizen"/> and <see cref="Blacksmith"/>.
/// </summary>
public class CharactersTests
{
    private readonly World _world = new TestWorldBuilder().Build();

    [Fact]
    public void Hero_AssignsIdNameAndResources()
    {
        Guid id = Guid.NewGuid();

        Hero hero = new Hero(id, "Potamia", 120, 80);

        Assert.Equal(id, hero.Id);
        Assert.Equal("Potamia", hero.Name);
        Assert.Equal(120, hero.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(80, hero.GetResourceMaxValue(CharacterResource.Sp));
        Assert.Null(hero.Conversation);
    }

    [Fact]
    public void Hero_GetAction_ReturnsTheQueuedActionOnlyOnce()
    {
        Hero hero = TestCharacters.CreateHero();
        PassAction action = new PassAction();
        hero.SetNextAction(action);

        Assert.Same(action, hero.GetAction(_world));
        Assert.Null(hero.GetAction(_world));
    }

    [Fact]
    public void Citizen_AssignsIdNameAndResources_AndPasses()
    {
        Guid id = Guid.NewGuid();

        Citizen citizen = new Citizen(id, "Anna");
        World world = new TestWorldBuilder().WithInhabitant(citizen, new Point(1, 1)).WithInhabitant(TestCharacters.CreateHero(), new Point(1, 2)).Build();

        Assert.Equal(id, citizen.Id);
        Assert.Equal("Anna", citizen.Name);
        Assert.Equal(100, citizen.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(50, citizen.GetResourceMaxValue(CharacterResource.Sp));
        Assert.Null(citizen.Conversation);
        Assert.IsType<PassAction>(citizen.GetAction(world));
    }

    [Fact]
    public void Blacksmith_HasTheBlacksmithConversation_AndPasses()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        World world = new TestWorldBuilder().WithInhabitant(blacksmith, new Point(1, 1)).WithInhabitant(TestCharacters.CreateHero(), new Point(1, 2)).Build();

        Assert.Equal("Rickard", blacksmith.Name);
        Assert.Equal(100, blacksmith.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(50, blacksmith.GetResourceMaxValue(CharacterResource.Sp));
        Assert.IsType<BlacksmithConversation>(blacksmith.Conversation);
        Assert.IsType<PassAction>(blacksmith.GetAction(world));
    }
}
