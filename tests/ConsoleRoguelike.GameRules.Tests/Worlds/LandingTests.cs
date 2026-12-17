namespace ConsoleRoguelike.GameRules.Tests.Worlds;

/// <summary>
/// Where the companions of a traveller land (<see cref="World.ChangeMap"/>): away from entrances and open borders.
/// </summary>
public class LandingTests
{
    private readonly List<TestPlayer> _party = Enumerable.Range(0, 8).Select(x => new TestPlayer($"Player {x}")).ToList();

    private World CreateWorld()
    {
        TestWorldBuilder builder = new TestWorldBuilder().WithHero(_party[0], new Point(0, 0));
        for (int i = 1; i < _party.Count; i++)
        {
            builder.WithPlayer(_party[i], new Point(i, 0));
        }
        return builder.Build();
    }

    private static TileMap CreateMap(int width = 10, int height = 10)
    {
        return new TestWorldBuilder().WithSize(width, height).Build().CurrentMap;
    }

    private List<Point> Companions(TileMap map)
    {
        return _party.Skip(1).Select(map.GetInhabitantPosition).ToList();
    }

    [Fact]
    public void ByAnEntrance_NoCompanionLandsNextToIt()
    {
        World world = CreateWorld();
        TileMap destination = CreateMap();
        destination.AddTransition(new Point(5, 5), new MapTransition(world.CurrentMap, new Point(0, 5)));

        world.ChangeMap(destination, new Point(5, 6), _party[0]);

        Assert.Equal(new Point(5, 6), destination.GetInhabitantPosition(_party[0]));
        Assert.All(Companions(destination), x => Assert.False(destination.IsNextToExit(x)));
        Assert.DoesNotContain(new Point(5, 5), Companions(destination));
    }

    [Fact]
    public void ByAnOpenBorder_NoCompanionLandsOnItsEdge()
    {
        World world = CreateWorld();
        TileMap destination = CreateMap();
        destination.ConnectBorder(MapBorder.South, world.CurrentMap);

        world.ChangeMap(destination, new Point(4, 9), _party[0]);

        Assert.Equal(new Point(4, 9), destination.GetInhabitantPosition(_party[0]));
        Assert.All(Companions(destination), x => Assert.True(x.Y < 9, $"{x} is on the border"));
    }

    [Fact]
    public void WithoutATileAwayFromExits_TheNearestFreeOneIsUsed()
    {
        TileMap map = CreateMap(3, 1);
        map.AddTransition(new Point(2, 0), new MapTransition(CreateMap(), new Point(1, 1)));
        map.AddInhabitant(new TestCreature(), new Point(0, 0));

        Assert.Equal(new Point(1, 0), map.GetNearestFreePositionAwayFromExits(new Point(0, 0)));
    }

    [Fact]
    public void ATileBeyondATransition_IsNotReached()
    {
        TileMap map = CreateMap(6, 1);
        map.AddTransition(new Point(2, 0), new MapTransition(CreateMap(), new Point(1, 1)));
        map.AddInhabitant(new TestCreature(), new Point(0, 0));

        Assert.Equal(new Point(1, 0), map.GetNearestFreePositionAwayFromExits(new Point(0, 0)));
    }

    [Fact]
    public void TheSearchAlsoStartsFromAnEntrance()
    {
        TileMap map = CreateMap();
        map.AddTransition(new Point(5, 5), new MapTransition(CreateMap(), new Point(1, 1)));
        map.AddInhabitant(new TestCreature(), new Point(5, 5));

        Point position = map.GetNearestFreePositionAwayFromExits(new Point(5, 5));

        Assert.False(map.IsNextToExit(position));
        Assert.Equal(2, Math.Abs(position.X - 5) + Math.Abs(position.Y - 5));
    }

    [Fact]
    public void ATeleport_IsNotAnExit()
    {
        TileMap map = CreateMap();
        map.AddTransition(new Point(5, 5), new MapTransition(map, new Point(1, 1)));

        Assert.False(map.IsNextToExit(new Point(5, 4)));
    }
}
