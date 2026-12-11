using ConsoleRoguelike.GameRules.Maps.MapObjects;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Tests.Maps;

public class TileMapTests
{
    private readonly EventBag _eventBag = new EventBag();

    private static TileMap CreateMap(int width, int height, params Point[] walls)
    {
        Tile[,] tiles = new Tile[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                tiles[x, y] = Tile.StoneFloor;
            }
        }
        foreach (Point wall in walls)
        {
            tiles[wall.X, wall.Y] = Tile.StoneWall;
        }
        return new TileMap(tiles);
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new TileMap(null));
        Assert.Throws<ArgumentNullException>(() => new TileMap(new Tile[1, 1], null, new Dictionary<Point, ItemContainer>()));
        Assert.Throws<ArgumentNullException>(() => new TileMap(new Tile[1, 1], new Dictionary<Guid, MapObject<TileInhabitant>>(), null));
    }

    [Fact]
    public void WidthAndHeight_ComeFromTheTileArray()
    {
        TileMap map = CreateMap(7, 3);

        Assert.Equal(7, map.Width);
        Assert.Equal(3, map.Height);
        Assert.Empty(map.Inhabitants);
        Assert.Empty(map.ItemContainers);
    }

    [Fact]
    public void SetTile_And_GetTile_UseXYCoordinates()
    {
        TileMap map = CreateMap(5, 3);

        map.SetTile(4, 1, Tile.Water);

        Assert.Equal(Tile.Water, map.GetTile(4, 1));
        Assert.Equal(Tile.Water, map.GetTile(new Point(4, 1)));
        Assert.Equal(Tile.Water, map.Tiles[4, 1]);
        Assert.Equal(Tile.StoneFloor, map.GetTile(1, 1));
    }

    [Theory]
    [InlineData(0, 0, false)]
    [InlineData(4, 2, false)]
    [InlineData(-1, 0, true)]
    [InlineData(0, -1, true)]
    [InlineData(5, 0, true)]
    [InlineData(0, 3, true)]
    public void IsOutOfBounds_ChecksBothAxes(int x, int y, bool expected)
    {
        Assert.Equal(expected, CreateMap(5, 3).IsOutOfBounds(new Point(x, y)));
    }

    [Fact]
    public void AddInhabitant_PlacesItOnTheMap()
    {
        TileMap map = CreateMap(5, 5);
        TestCreature creature = new TestCreature();

        map.AddInhabitant(creature, new Point(2, 3));

        Assert.True(map.InhabitantExists(creature));
        Assert.Equal(new Point(2, 3), map.GetInhabitantPosition(creature));
        Assert.Same(creature, map.GetInhabitantAt(new Point(2, 3)));
        Assert.True(map.IsOccupied(new Point(2, 3)));
        Assert.True(map.IsOccupied(2, 3));
        Assert.False(map.IsOccupied(3, 2));
    }

    [Fact]
    public void AddInhabitant_OccupiedTile_Throws()
    {
        TileMap map = CreateMap(5, 5);
        map.AddInhabitant(new TestCreature(), new Point(1, 1));

        Assert.Throws<Exception>(() => map.AddInhabitant(new TestCreature(), new Point(1, 1)));
    }

    [Fact]
    public void AddInhabitant_AlreadyOnTheMap_Throws()
    {
        TileMap map = CreateMap(5, 5);
        TestCreature creature = new TestCreature();
        map.AddInhabitant(creature, new Point(1, 1));

        Assert.Throws<Exception>(() => map.AddInhabitant(creature, new Point(2, 2)));
    }

    [Fact]
    public void GetInhabitantAt_EmptyTile_ReturnsNull()
    {
        Assert.Null(CreateMap(5, 5).GetInhabitantAt(new Point(1, 1)));
    }

    [Fact]
    public void MoveInhabitant_ChangesItsPosition()
    {
        TileMap map = CreateMap(5, 5);
        TestCreature creature = new TestCreature();
        map.AddInhabitant(creature, new Point(1, 1));

        map.MoveInhabitant(creature, new Point(4, 0));

        Assert.Equal(new Point(4, 0), map.GetInhabitantPosition(creature));
        Assert.Null(map.GetInhabitantAt(new Point(1, 1)));
    }

    [Fact]
    public void MoveInhabitant_OutOfBounds_IsIgnored()
    {
        TileMap map = CreateMap(5, 5);
        TestCreature creature = new TestCreature();
        map.AddInhabitant(creature, new Point(1, 1));

        map.MoveInhabitant(creature, new Point(5, 1));

        Assert.Equal(new Point(1, 1), map.GetInhabitantPosition(creature));
    }

    [Fact]
    public void RemoveInhabitant_TakesItOffTheMap()
    {
        TileMap map = CreateMap(5, 5);
        TestCreature creature = new TestCreature();
        map.AddInhabitant(creature, new Point(1, 1));

        map.RemoveInhabitant(creature);

        Assert.False(map.InhabitantExists(creature));
        Assert.False(map.IsOccupied(new Point(1, 1)));
    }

    [Fact]
    public void AddItem_FirstItemOnATile_CreatesAContainerAndEmitsEvent()
    {
        TileMap map = CreateMap(5, 5);
        Item item = TestItems.Create();

        map.AddItem(item, new Point(2, 2), _eventBag);

        ItemContainer container = map.GetItemContainerAt(new Point(2, 2));
        Assert.Equal(new[] { item }, container.Items);
        ItemContainerAddedToMapEvent added = Assert.IsType<ItemContainerAddedToMapEvent>(Assert.Single(_eventBag.Events));
        Assert.Same(map, added.TileMap);
        Assert.Equal(new Point(2, 2), added.Position);
        Assert.Same(container, added.ItemContainer);
    }

    [Fact]
    public void AddItem_TileWithItems_AddsToTheSameContainerWithoutEvent()
    {
        TileMap map = CreateMap(5, 5);
        map.AddItem(TestItems.Create(), new Point(2, 2), _eventBag);
        EventBag eventBag = new EventBag();

        map.AddItem(TestItems.Create(), new Point(2, 2), eventBag);

        Assert.Equal(2, map.GetItemContainerAt(new Point(2, 2)).Count());
        Assert.Empty(eventBag.Events);
    }

    [Fact]
    public void AddItem_BeneathAnInhabitantThatAllowsIt_Succeeds()
    {
        TileMap map = CreateMap(5, 5);
        map.AddInhabitant(new TestCreature(), new Point(2, 2));

        map.AddItem(TestItems.Create(), new Point(2, 2), _eventBag);

        Assert.NotNull(map.GetItemContainerAt(new Point(2, 2)));
    }

    [Fact]
    public void AddItem_BeneathAnInhabitantThatDoesNotAllowIt_Throws()
    {
        TileMap map = CreateMap(5, 5);
        map.AddInhabitant(new TestTradeStand(new TestHumanoid()), new Point(2, 2));

        Assert.Throws<Exception>(() => map.AddItem(TestItems.Create(), new Point(2, 2), _eventBag));
        Assert.Null(map.GetItemContainerAt(new Point(2, 2)));
    }

    [Fact]
    public void RemoveItem_SomeItemsLeft_KeepsTheContainer()
    {
        TileMap map = CreateMap(5, 5);
        Item removed = TestItems.Create();
        Item kept = TestItems.Create();
        map.AddItem(removed, new Point(2, 2), _eventBag);
        map.AddItem(kept, new Point(2, 2), _eventBag);
        EventBag eventBag = new EventBag();

        map.RemoveItem(removed, new Point(2, 2), eventBag);

        Assert.Equal(new[] { kept }, map.GetItemContainerAt(new Point(2, 2)).Items);
        Assert.Empty(eventBag.Events);
    }

    [Fact]
    public void RemoveItem_LastItem_RemovesTheContainerAndEmitsEvent()
    {
        TileMap map = CreateMap(5, 5);
        Item item = TestItems.Create();
        map.AddItem(item, new Point(2, 2), _eventBag);
        EventBag eventBag = new EventBag();

        map.RemoveItem(item, new Point(2, 2), eventBag);

        Assert.Null(map.GetItemContainerAt(new Point(2, 2)));
        Assert.False(map.ItemContainers.ContainsKey(new Point(2, 2)));
        ItemContainerRemovedFromMapEvent removedEvent = Assert.IsType<ItemContainerRemovedFromMapEvent>(Assert.Single(eventBag.Events));
        Assert.Equal(new Point(2, 2), removedEvent.Position);
    }

    [Fact]
    public void GetItemContainerAt_TileWithoutItems_ReturnsNull()
    {
        Assert.Null(CreateMap(5, 5).GetItemContainerAt(new Point(0, 0)));
    }

    [Fact]
    public void GetRandomAdjacentTile_ReturnsEveryNeighbourIncludingDiagonals()
    {
        TileMap map = CreateMap(5, 5);
        HashSet<Point> results = new HashSet<Point>();

        for (int i = 0; i < 1000 && results.Count < 8; i++)
        {
            results.Add(map.GetRandomAdjacentTile(new Point(2, 2)));
        }

        Assert.Equal(new HashSet<Point>
        {
            new Point(1, 1), new Point(2, 1), new Point(3, 1),
            new Point(1, 2), new Point(3, 2),
            new Point(1, 3), new Point(2, 3), new Point(3, 3),
        }, results);
    }

    [Fact]
    public void GetRandomAdjacentTile_InACorner_OnlyReturnsTilesInsideTheMap()
    {
        TileMap map = CreateMap(5, 5);
        HashSet<Point> results = new HashSet<Point>();

        for (int i = 0; i < 500; i++)
        {
            results.Add(map.GetRandomAdjacentTile(new Point(0, 0)));
        }

        Assert.Equal(new HashSet<Point> { new Point(1, 0), new Point(0, 1), new Point(1, 1) }, results);
    }

    [Fact]
    public void GetRandomTilePosition_ReturnsAPositionMatchingBothPredicates()
    {
        TileMap map = CreateMap(6, 6);
        map.SetTile(4, 1, Tile.Water);
        map.SetTile(5, 5, Tile.Water);

        for (int i = 0; i < 50; i++)
        {
            Point position = map.GetRandomTilePosition(x => x == Tile.Water, x => x.X == 4);
            Assert.Equal(new Point(4, 1), position);
        }
    }

    [Fact]
    public void GetRandomTilePosition_WithoutPositionPredicate_UsesOnlyTheTilePredicate()
    {
        TileMap map = CreateMap(4, 4);
        map.SetTile(3, 0, Tile.Water);

        Assert.Equal(new Point(3, 0), map.GetRandomTilePosition(x => x == Tile.Water));
    }

    [Fact]
    public void GetRandomTilePosition_NoMatchingTile_ReturnsNone()
    {
        Assert.Equal(Point.None, CreateMap(4, 4).GetRandomTilePosition(x => x == Tile.Water));
    }

    private static void AssertValidPath(TileMap map, Point origin, Point destination, List<Point> path)
    {
        Assert.NotEmpty(path);
        Assert.Equal(destination, path.Last());
        Point previous = origin;
        foreach (Point step in path)
        {
            Assert.True(previous.IsAdjacent(step), $"Step from {previous} to {step} is not a single orthogonal move");
            Assert.False(map.IsOutOfBounds(step));
            Assert.True(map.GetTile(step).IsWalkable(), $"Step {step} is not walkable");
            if (step != destination)
                Assert.False(map.IsOccupied(step), $"Step {step} is occupied");
            previous = step;
        }
    }

    [Fact]
    public void FindPath_OpenMap_ReturnsAShortestOrthogonalPathExcludingTheOrigin()
    {
        TileMap map = CreateMap(8, 6);
        Point origin = new Point(1, 1);
        Point destination = new Point(5, 4);

        List<Point> path = map.FindPath(origin, destination);

        AssertValidPath(map, origin, destination, path);
        Assert.Equal(7, path.Count);
        Assert.DoesNotContain(origin, path);
    }

    [Fact]
    public void FindPath_WallInTheWay_GoesAroundIt()
    {
        Point[] wall = { new Point(3, 0), new Point(3, 1), new Point(3, 2), new Point(3, 3) };
        TileMap map = CreateMap(7, 5, wall);
        Point origin = new Point(1, 1);
        Point destination = new Point(5, 1);

        List<Point> path = map.FindPath(origin, destination);

        AssertValidPath(map, origin, destination, path);
        Assert.Contains(new Point(3, 4), path);
    }

    [Fact]
    public void FindPath_OccupiedTilesInTheWay_GoesAroundThem()
    {
        TileMap map = CreateMap(5, 3);
        map.AddInhabitant(new TestCreature(), new Point(2, 0));
        map.AddInhabitant(new TestCreature(), new Point(2, 1));
        Point origin = new Point(0, 0);
        Point destination = new Point(4, 0);

        List<Point> path = map.FindPath(origin, destination);

        AssertValidPath(map, origin, destination, path);
        Assert.Contains(new Point(2, 2), path);
    }

    [Fact]
    public void FindPath_OccupiedDestination_CanStillBeReached()
    {
        TileMap map = CreateMap(5, 5);
        TestCreature walker = new TestCreature();
        map.AddInhabitant(walker, new Point(0, 2));
        map.AddInhabitant(new TestCreature(), new Point(4, 2));

        List<Point> path = map.FindPath(new Point(0, 2), new Point(4, 2));

        AssertValidPath(map, new Point(0, 2), new Point(4, 2), path);
        Assert.Equal(4, path.Count);
    }

    [Fact]
    public void FindPath_UnreachableDestination_ReturnsAnEmptyPath()
    {
        Point[] wall = { new Point(2, 0), new Point(2, 1), new Point(2, 2), new Point(2, 3), new Point(2, 4) };
        TileMap map = CreateMap(5, 5, wall);

        Assert.Empty(map.FindPath(new Point(0, 2), new Point(4, 2)));
    }

    [Fact]
    public void FindPath_ToTheOrigin_ReturnsAnEmptyPath()
    {
        Assert.Empty(CreateMap(5, 5).FindPath(new Point(2, 2), new Point(2, 2)));
    }

    [Theory]
    [InlineData(0, 0, 9, 4)]
    [InlineData(9, 4, 0, 0)]
    [InlineData(9, 0, 0, 4)]
    [InlineData(0, 4, 9, 4)]
    public void FindPath_BetweenMapBorders_Works(int originX, int originY, int destinationX, int destinationY)
    {
        TileMap map = CreateMap(10, 5);
        Point origin = new Point(originX, originY);
        Point destination = new Point(destinationX, destinationY);

        List<Point> path = map.FindPath(origin, destination);

        AssertValidPath(map, origin, destination, path);
        Assert.Equal(Math.Abs(destinationX - originX) + Math.Abs(destinationY - originY), path.Count);
    }

    [Fact]
    public void FindPath_NonSquareMap_KeepsXAndYApart()
    {
        TileMap map = CreateMap(12, 3);
        Point origin = new Point(0, 1);
        Point destination = new Point(11, 1);

        List<Point> path = map.FindPath(origin, destination);

        Assert.Equal(Enumerable.Range(1, 11).Select(x => new Point(x, 1)), path);
    }

    [Fact]
    public void FindPath_DetourOutsideTheSearchArea_IsNotFound()
    {
        Point[] wall = { new Point(5, 0), new Point(5, 1), new Point(5, 2), new Point(5, 3), new Point(5, 4), new Point(5, 5), new Point(5, 6) };
        TileMap map = CreateMap(11, 10, wall);
        Point origin = new Point(3, 3);
        Point destination = new Point(7, 3);

        Assert.Empty(map.FindPath(origin, destination, extraAreaSize: 1));
        AssertValidPath(map, origin, destination, map.FindPath(origin, destination, extraAreaSize: 5));
    }
}
