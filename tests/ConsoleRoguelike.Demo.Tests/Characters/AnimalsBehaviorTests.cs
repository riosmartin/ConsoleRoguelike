using ConsoleRoguelike.Demo.Worlds.MapGenerators;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Tests.Characters;

/// <summary>
/// Who each animal attacks or runs away from, and at which distance.
/// </summary>
public class AnimalsBehaviorTests
{
    private static readonly Point AnimalPosition = new Point(0, 0);

    private readonly Wolf _wolf = new Wolf(Guid.NewGuid());
    private readonly Bunny _bunny = new Bunny(Guid.NewGuid());
    private readonly GiantRat _rat = new GiantRat(Guid.NewGuid());
    private readonly Hero _hero = TestCharacters.CreateHero();
    private readonly EventBag _eventBag = new EventBag();

    /// <summary>
    /// A corridor with the animal at its left end.
    /// </summary>
    private static World CreateCorridor(Character animal, Character other, int distance)
    {
        return new TestWorldBuilder().WithSize(distance + 1, 1).WithInhabitant(animal, AnimalPosition).WithInhabitant(other, new Point(distance, 0)).Build();
    }

    /// <summary>
    /// Whether the wolf goes for the other character, which is at its right in a corridor.
    /// It blocks that side, so a wolf that is only roaming always goes to the left.
    /// </summary>
    private static bool IsTarget(Character other, int distance)
    {
        Wolf wolf = new Wolf(Guid.NewGuid());
        World world = new TestWorldBuilder().WithSize(30, 1).WithInhabitant(wolf, new Point(15, 0)).WithInhabitant(other, new Point(15 + distance, 0)).Build();

        return wolf.GetAction(world) switch
        {
            MeleeAttackAction => true,
            WalkAction walk => walk.Direction == new Point(1, 0),
            _ => false,
        };
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(3, false)]
    public void GiantRat_AttacksWhoeverIsWithinTwoTiles(int distance, bool expected)
    {
        World world = CreateCorridor(_rat, _hero, distance);

        //It also wanders at random, so it is watched for long enough.
        int reactions = Enumerable.Range(0, 100).Count(_ => _rat.GetAction(world) is not PassAction);

        if (expected)
            Assert.Equal(100, reactions);
        else
            Assert.InRange(reactions, 1, 50);
    }

    [Fact]
    public void GiantRat_IgnoresTheWildernessUntilItIsAttacked()
    {
        World world = CreateCorridor(_rat, _wolf, 1);
        Assert.IsType<PassAction>(_rat.GetAction(world));
        Assert.IsNotType<MeleeAttackAction>(_wolf.GetAction(world));

        new MeleeAttackAction(AnimalPosition).Perform(_wolf, world, _eventBag);

        Assert.IsType<MeleeAttackAction>(_rat.GetAction(world));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(5, true)]
    [InlineData(6, false)]
    public void Wolf_AttacksAnyoneFromOutsideTheWildernessWithinFiveTiles(int distance, bool expected)
    {
        foreach (Character other in new Character[] { _hero, TestCharacters.CreateCitizen(), new Bandit(Guid.NewGuid(), "Bandit") })
        {
            Assert.Equal(expected, IsTarget(other, distance));
        }
    }

    [Theory]
    [InlineData(6, true)]
    [InlineData(7, false)]
    public void Wolf_HuntsAnyPreyInSightEvenFromTheWilderness(int distance, bool expected)
    {
        Assert.Equal(expected, IsTarget(_bunny, distance));
    }

    [Fact]
    public void Wolf_IgnoresOtherWolvesRatsAndPeopleOfTheWilderness()
    {
        Bandit forestRobber = new Bandit(Guid.NewGuid(), "Robber");
        forestRobber.AddFaction(CharacterFaction.Wilderness);

        Assert.False(IsTarget(new Wolf(Guid.NewGuid()), 2));
        Assert.False(IsTarget(_rat, 2));
        Assert.False(IsTarget(forestRobber, 2));
    }

    [Fact]
    public void Wolf_ChasingABunny_IgnoresTheHeroUntilItAttacks()
    {
        World world = new TestWorldBuilder().WithInhabitant(_wolf, new Point(5, 5)).WithInhabitant(_bunny, new Point(9, 5)).WithInhabitant(_hero, new Point(14, 14)).Build();
        Assert.Equal(new Point(1, 0), Assert.IsType<WalkAction>(_wolf.GetAction(world)).Direction);

        world.CurrentMap.MoveInhabitant(_hero, new Point(4, 5));
        Assert.Equal(new Point(1, 0), Assert.IsType<WalkAction>(_wolf.GetAction(world)).Direction);

        new MeleeAttackAction(new Point(5, 5)).Perform(_hero, world, _eventBag);
        Assert.Equal(new Point(4, 5), Assert.IsType<MeleeAttackAction>(_wolf.GetAction(world)).Target);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void Bunny_SomeoneNearby_RunsAwayOneStepPerTurn(int distance)
    {
        World world = new TestWorldBuilder().WithSize(31, 1).WithInhabitant(_bunny, new Point(15, 0)).WithInhabitant(_hero, new Point(15 - distance, 0)).Build();

        new GameEngine(world).Next(_eventBag);

        Assert.Equal(new Point(16, 0), world.CurrentMap.GetInhabitantPosition(_bunny));
    }

    [Fact]
    public void Bunny_SomeoneAtExactlyFiveTiles_RunsAway()
    {
        World world = new TestWorldBuilder().WithSize(31, 1).WithInhabitant(_bunny, new Point(15, 0)).WithInhabitant(_hero, new Point(10, 0)).Build();

        for (int i = 0; i < 20; i++)
        {
            Assert.Equal(new Point(1, 0), Assert.IsType<WalkAction>(_bunny.GetAction(world)).Direction);
        }
    }

    [Fact]
    public void Bunny_OtherBunniesOrSomeoneFarther_DoesNotRunAway()
    {
        World world = new TestWorldBuilder().WithSize(31, 1)
                                            .WithInhabitant(_bunny, new Point(15, 0))
                                            .WithInhabitant(new Bunny(Guid.NewGuid()), new Point(12, 0))
                                            .WithInhabitant(_hero, new Point(21, 0))
                                            .Build();

        Assert.Contains(Enumerable.Range(0, 100).Select(_ => _bunny.GetAction(world)), x => x is PassAction);
    }

    [Fact]
    public void ForestWithWolvesAndBunnies_PlaysWithoutInvalidActionsAndTheBunniesSurviveForAWhile()
    {
        TileMap map = new ForestMapGenerator(128, 64, new Random(1), Enum.GetValues<MapBorder>()).Generate();
        _hero.AddFaction(CharacterFaction.Wilderness);
        List<Character> characters = new List<Character> { _hero };
        for (int i = 0; i < 5; i++)
        {
            characters.Add(new Wolf(Guid.NewGuid()));
            characters.Add(new Bunny(Guid.NewGuid()));
        }
        Random random = new Random(1);
        List<Point> positions = MapAnalysis.Positions(map).Where(x => map.IsWalkable(x) && !map.IsOccupied(x)).ToList();
        foreach (Character character in characters)
        {
            Assert.NotEmpty(positions);
            Point position = positions[random.Next(positions.Count)];
            map.AddInhabitant(character, position);
            positions.RemoveAll(x => x.Distance(position) <= 8);
        }
        World world = new TestWorldBuilder().WithHero(_hero).Build();
        world.SetMap(map);
        world.Initialize();
        GameEngine engine = new GameEngine(world);
        List<CharacterAction> invalidActions = new List<CharacterAction>();
        engine.OnInvalidActionResult += (_, action, _) => invalidActions.Add(action);

        for (int i = 0; i < 200; i++)
        {
            _hero.SetNextAction(new PassAction());
            engine.Next(_eventBag);
        }

        Assert.Empty(invalidActions);
        Assert.Equal(5, map.Inhabitants.Values.Count(x => x.Object is Wolf));
        Assert.Contains(map.Inhabitants.Values, x => x.Object is Bunny);
        Assert.All(_eventBag.Events.OfType<MeleeAttackEvent>(), x => Assert.IsType<Bunny>(x.Target));
    }
}
