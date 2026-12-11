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

    private static void Kill(Character character, World world, EventBag eventBag)
    {
        character.ReceiveAttack(new Attack(character, AttackType.True, DamageType.True, 9999, 100, 0, null), world, eventBag);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Next_HeroKillsItself_EndsTheGameWhateverItsPlaceInTheTurnOrder(bool isLast)
    {
        EventBag eventBag = new EventBag();
        TestCreature other = CreatePassingCreature("Other");
        World world = isLast ? CreateWorld(other, _hero) : CreateWorld(_hero, other);
        GameEngine engine = new GameEngine(world);
        engine.Next(eventBag);
        int otherActions = other.GetActionCalls;
        _hero.SetNextAction(new CastSelfTargetAbilityAction(new LethalAbility()));

        engine.Next(eventBag);
        engine.Next(eventBag);

        Assert.True(world.IsHeroDead);
        Assert.Equal(otherActions, other.GetActionCalls);
        Assert.Same(_hero, Assert.Single(eventBag.Events.OfType<PlayerCharacterDiedEvent>()).Character);
    }

    [Fact]
    public void Next_HeroStarvesAloneOnTheMap_EndsTheGame()
    {
        EventBag eventBag = new EventBag();
        World world = CreateWorld(_hero);
        _hero.AlterResourceCurrentValue(CharacterResource.Food, -100, eventBag);
        _hero.AlterResourceCurrentValue(CharacterResource.Hp, -99, eventBag);
        GameEngine engine = new GameEngine(world);
        _hero.SetNextAction(new PassAction());

        engine.Next(eventBag);
        engine.Next(eventBag);

        Assert.True(world.IsHeroDead);
        Assert.Single(eventBag.Events.OfType<PlayerCharacterDiedEvent>());
    }

    [Fact]
    public void Next_NpcKillsTheHero_StopsPlayingItsTurn()
    {
        EventBag eventBag = new EventBag();
        TestCreature killer = new TestCreature("Killer");
        killer.ActionProvider = world =>
        {
            Kill(_hero, world, eventBag);
            return new WalkAction(new Point(0, 1));
        };
        World world = CreateWorld(killer, _hero);

        new GameEngine(world).Next(eventBag);

        Assert.True(world.IsHeroDead);
        Assert.Equal(1, killer.GetActionCalls);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Next_NpcKillsItself_TheFollowingCharacterPlays(bool isLast)
    {
        EventBag eventBag = new EventBag();
        TestCreature suicidal = new TestCreature("Suicidal") { ActionProvider = _ => new CastSelfTargetAbilityAction(new LethalAbility()) };
        TestCreature other = CreatePassingCreature("Other");
        World world = isLast ? CreateWorld(_hero, other, suicidal) : CreateWorld(suicidal, other, _hero);
        GameEngine engine = new GameEngine(world);
        _hero.SetNextAction(isLast ? new PassAction() : null);

        engine.Next(eventBag);

        Assert.Equal(1, suicidal.GetActionCalls);
        Assert.Equal(1, other.GetActionCalls);
        Assert.False(world.CurrentMap.InhabitantExists(suicidal));
        Assert.False(world.IsHeroDead);
        Assert.Same(_hero, world.CurrentCharacter());
        Assert.Equal(isLast ? 1 : 0, world.CurrentRound);
        Assert.Empty(eventBag.Events.OfType<PlayerCharacterDiedEvent>());
    }
}
