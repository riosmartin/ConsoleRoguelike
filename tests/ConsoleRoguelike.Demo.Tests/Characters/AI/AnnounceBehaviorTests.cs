namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

public class AnnounceBehaviorTests
{
    private static readonly Point Post = new Point(20, 20);
    private readonly TownCrier _crier = new TownCrier(Guid.NewGuid(), "Tobias");
    private readonly Hero _hero = TestCharacters.CreateHero();
    private readonly AnnounceBehavior _behavior = new AnnounceBehavior(new Random(7));
    private readonly EventBag _eventBag = new EventBag();

    private World CreateWorld(Point heroPosition, params Character[] others)
    {
        TestWorldBuilder builder = new TestWorldBuilder().WithSize(45, 45).WithInhabitant(_crier, Post).WithInhabitant(_hero, heroPosition);
        for (int i = 0; i < others.Length; i++)
        {
            builder.WithInhabitant(others[i], new Point(1 + i * 2, 1));
        }
        _crier.AssignPost(Post);
        return builder.Build();
    }

    private List<AnnounceAction> Ask(World world, int times = 600)
    {
        List<AnnounceAction> announced = new List<AnnounceAction>();
        for (int i = 0; i < times; i++)
        {
            if (_behavior.GetAction(_crier, world) is AnnounceAction action)
                announced.Add(action);
        }
        return announced;
    }

    [Theory]
    [InlineData(12, 0, true)]
    [InlineData(0, 12, true)]
    [InlineData(8, 8, true)]
    [InlineData(13, 0, false)]
    [InlineData(9, 9, false)]
    public void Announce_OnlyWhileSomeoneIsWithinTwelveTiles(int x, int y, bool heard)
    {
        World world = CreateWorld(Post + new Point(x, y));

        Assert.Equal(heard, Ask(world).Any());
    }

    [Fact]
    public void Announce_IsHeardThroughWalls()
    {
        TestWorldBuilder builder = new TestWorldBuilder().WithSize(45, 45).WithInhabitant(_crier, Post).WithInhabitant(_hero, Post + new Point(4, 0));
        for (int y = 0; y < 45; y++)
        {
            builder.WithTile(new Point(Post.X + 2, y), Tile.BrickWall);
        }
        _crier.AssignPost(Post);

        Assert.NotEmpty(Ask(builder.Build()));
    }

    [Fact]
    public void Announce_OnlyTellsWhoHeardIt()
    {
        Hero near = TestCharacters.CreateHero();
        Hero far = TestCharacters.CreateHero();
        World world = new World(new List<PlayerCharacter> { _hero, near, far }, new TestWorldBuilder().Build().Properties);
        world.SetMap(new TestWorldBuilder().WithSize(45, 45).Build().CurrentMap);
        world.CurrentMap.AddInhabitant(_crier, Post);
        world.CurrentMap.AddInhabitant(_hero, Post + new Point(2, 0));
        world.CurrentMap.AddInhabitant(far, Post + new Point(20, 20));
        world.CurrentMap.AddInhabitant(near, Post + new Point(0, 11));
        world.Initialize();
        _crier.AssignPost(Post);

        AnnounceAction action = Ask(world).First();

        Assert.Equal(new[] { _hero, near }, action.Listeners);
    }

    [Fact]
    public void Announce_IsOneOfTenTimes()
    {
        World world = CreateWorld(Post + new Point(2, 0));

        Assert.InRange(Ask(world, 20000).Count, 1800, 2200);
    }

    [Theory]
    [InlineData(99, false)]
    [InlineData(100, true)]
    public void Announce_WaitsAHundredRoundsAfterTheLastOne(int roundsAgo, bool announces)
    {
        World world = CreateWorld(Post + new Point(2, 0));
        _crier.RememberAnnouncement(CrierAnnouncement.AnotherFineDay, world.CurrentRound - roundsAgo);

        Assert.Equal(announces, Ask(world).Any());
    }

    [Fact]
    public void Announce_NeverTheSameLineTwiceInARow()
    {
        World world = CreateWorld(Post + new Point(2, 0));
        _crier.RememberAnnouncement(CrierAnnouncement.AnotherFineDay, world.CurrentRound - 100);

        List<CrierAnnouncement> lines = Ask(world, 4000).Select(x => x.Announcement).ToList();

        Assert.DoesNotContain(CrierAnnouncement.AnotherFineDay, lines);
        Assert.Contains(CrierAnnouncement.LongLiveTheKing, lines);
    }

    public static TheoryData<Type, CrierAnnouncement> LinesAboutPeople => new TheoryData<Type, CrierAnnouncement>
    {
        { typeof(Blacksmith), CrierAnnouncement.HammeringAtDawn },
        { typeof(Alchemist), CrierAnnouncement.TastingPotions },
        { typeof(MagicMerchant), CrierAnnouncement.SmokeAtTheEmporium },
        { typeof(FoodVendor), CrierAnnouncement.FreshVegetables },
        { typeof(Jeweller), CrierAnnouncement.RingsFreeOfCurses },
        { typeof(Innkeeper), CrierAnnouncement.StewAndBeer },
        { typeof(Banker), CrierAnnouncement.CountedCoins },
        { typeof(GeneralTrader), CrierAnnouncement.BobsSupplies },
    };

    [Theory]
    [MemberData(nameof(LinesAboutPeople))]
    public void Announce_LeavesOutWhoHasDied(Type personType, CrierAnnouncement line)
    {
        Character person = (Character)Activator.CreateInstance(personType, Guid.NewGuid(), "Someone");
        World world = CreateWorld(Post + new Point(2, 0), person);
        Assert.Contains(line, Ask(world, 3000).Select(x => x.Announcement));

        person.Die(world, _eventBag);

        Assert.DoesNotContain(line, Ask(world, 3000).Select(x => x.Announcement));
    }

    [Fact]
    public void Announce_EveryLineIsUsedWhileEveryoneLives()
    {
        Character[] people = LinesAboutPeople.Select(x => (Character)Activator.CreateInstance((Type)((object[])x)[0], Guid.NewGuid(), "Someone")).ToArray();
        World world = CreateWorld(Post + new Point(2, 0), people);

        Assert.Equal(Enum.GetValues<CrierAnnouncement>(), Ask(world, 5000).Select(x => x.Announcement).Distinct().OrderBy(x => x));
    }

    [Fact]
    public void Announce_SilentAwayFromItsPost()
    {
        World world = CreateWorld(Post + new Point(2, 0));
        world.CurrentMap.MoveInhabitant(_crier, Post + new Point(0, 1));

        Assert.Empty(Ask(world));
    }

    [Fact]
    public void Announce_SilentWhileThePartyIsWanted()
    {
        World world = CreateWorld(Post + new Point(2, 0));
        world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, _eventBag);

        Assert.Empty(Ask(world));
    }
}
