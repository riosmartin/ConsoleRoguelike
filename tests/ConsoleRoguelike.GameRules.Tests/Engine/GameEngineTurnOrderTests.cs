using ConsoleRoguelike.GameRules.Engine;

namespace ConsoleRoguelike.GameRules.Tests.Engine;

public class GameEngineTurnOrderTests
{
    private readonly TestPlayer _hero = new TestPlayer("Hero");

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

    private static TestCreature CreatePassingCreature(string name, int maxHp = 100)
    {
        return new TestCreature(name, maxHp) { ActionProvider = _ => new PassAction() };
    }

    [Fact]
    public void Next_CharactersPass_EveryoneGetsATurnUntilTheHeroMustAct()
    {
        TestCreature first = CreatePassingCreature("First");
        TestCreature second = CreatePassingCreature("Second");
        World world = CreateWorld(first, second, _hero);

        new GameEngine(world).Next(new EventBag());

        Assert.Equal(1, first.GetActionCalls);
        Assert.Equal(1, second.GetActionCalls);
        Assert.Same(_hero, world.CurrentCharacter());
    }

    [Fact]
    public void Next_CharacterStarvesToDeathAtTheEndOfItsTurn_TheFollowingCharacterStillPlays()
    {
        EventBag eventBag = new EventBag();
        TestCreature starving = CreatePassingCreature("Starving", maxHp: 1);
        starving.AlterResourceCurrentValue(CharacterResource.Food, -100, eventBag);
        TestCreature follower = CreatePassingCreature("Follower");
        World world = CreateWorld(starving, follower, _hero);

        new GameEngine(world).Next(eventBag);

        Assert.Contains(eventBag.Events, x => x is CharacterDiedEvent died && died.Character == starving);
        Assert.False(world.CurrentMap.InhabitantExists(starving));
        Assert.Equal(1, follower.GetActionCalls);
        Assert.Same(_hero, world.CurrentCharacter());
    }

    [Fact]
    public void Next_LastCharacterStarvesToDeath_TheFirstCharacterPlaysInANewRound()
    {
        EventBag eventBag = new EventBag();
        TestCreature first = CreatePassingCreature("First");
        TestCreature starving = CreatePassingCreature("Starving", maxHp: 1);
        starving.AlterResourceCurrentValue(CharacterResource.Food, -100, eventBag);
        World world = CreateWorld(_hero, first, starving);
        GameEngine engine = new GameEngine(world);
        engine.Next(eventBag);
        _hero.SetNextAction(new PassAction());

        engine.Next(eventBag);

        Assert.False(world.CurrentMap.InhabitantExists(starving));
        Assert.Equal(1, first.GetActionCalls);
        Assert.Equal(1, world.CurrentRound);
        Assert.Same(_hero, world.CurrentCharacter());
    }
}
