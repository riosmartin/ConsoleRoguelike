namespace ConsoleRoguelike.GameRules.Tests.Worlds;

public class WorldTests
{
    private readonly TestPlayer _hero = new TestPlayer("Hero");
    private readonly TestCreature _first = new TestCreature("First");
    private readonly TestCreature _second = new TestCreature("Second");

    private World CreateWorld(params Character[] characters)
    {
        World world = new World(_hero, new WorldProperties(new CharacterAbilities(new Dictionary<Type, CharacterAbility>()),
                                                           new ItemEnchantments(new List<ItemEnchantment>()),
                                                           new List<Type>(),
                                                           new Dictionary<Type, HumanoidBlueprint>()));
        TileMap map = new TileMap(new Tile[5, 5]);
        for (int i = 0; i < characters.Length; i++)
        {
            map.AddInhabitant(characters[i], new Point(i, 0));
        }
        world.SetMap(map);
        world.Initialize();
        return world;
    }

    [Fact]
    public void Initialize_QueuesTheMapCharactersInOrder()
    {
        World world = CreateWorld(_first, _second, _hero);

        Assert.Same(_first, world.CurrentCharacter());
        Assert.Equal(0, world.CurrentRound);
    }

    [Fact]
    public void AdvanceTurn_GoesThroughEveryCharacterAndCountsRounds()
    {
        World world = CreateWorld(_first, _second, _hero);

        world.AdvanceTurn();
        Assert.Same(_second, world.CurrentCharacter());
        world.AdvanceTurn();
        Assert.Same(_hero, world.CurrentCharacter());
        Assert.Equal(0, world.CurrentRound);

        world.AdvanceTurn();
        Assert.Same(_first, world.CurrentCharacter());
        Assert.Equal(1, world.CurrentRound);
    }

    [Fact]
    public void RemoveCharacter_RemovesItFromTheMapAndTheTurnOrder()
    {
        World world = CreateWorld(_first, _second, _hero);

        world.RemoveCharacter(_second);
        world.AdvanceTurn();

        Assert.False(world.CurrentMap.InhabitantExists(_second));
        Assert.Same(_hero, world.CurrentCharacter());
    }

    [Fact]
    public void RemoveCharacter_CurrentCharacter_ItsFollowerPlaysNext()
    {
        World world = CreateWorld(_first, _second, _hero);

        world.RemoveCharacter(_first);
        world.AdvanceTurn();

        Assert.Same(_second, world.CurrentCharacter());
        Assert.Equal(0, world.CurrentRound);
    }

    [Fact]
    public void RemoveCharacter_CurrentLastCharacter_TheFirstPlaysNextInANewRound()
    {
        World world = CreateWorld(_first, _hero, _second);
        world.AdvanceTurn();
        world.AdvanceTurn();

        world.RemoveCharacter(_second);
        world.AdvanceTurn();

        Assert.Same(_first, world.CurrentCharacter());
        Assert.Equal(1, world.CurrentRound);
    }
}
