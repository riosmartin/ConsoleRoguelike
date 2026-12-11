namespace ConsoleRoguelike.GameRules.Tests.Maps;

/// <summary>
/// The field of view of a <see cref="TileMap"/>. Maps are drawn as text: '#' blocks vision, '.' doesn't and '@' is the origin.
/// </summary>
public class TileMapFieldOfViewTests
{
    private static (TileMap Map, Point Origin) Parse(params string[] rows)
    {
        Point origin = Point.None;
        Tile[,] tiles = new Tile[rows[0].Length, rows.Length];
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                tiles[x, y] = rows[y][x] == '#' ? Tile.StoneWall : Tile.StoneFloor;
                if (rows[y][x] == '@')
                    origin = new Point(x, y);
            }
        }
        return (new TileMap(tiles), origin);
    }

    //Draws the field of view: '#' and '.' are visible tiles, '?' are the ones not in view.
    private static string[] Draw(TileMap map, Point origin, int range)
    {
        HashSet<Point> visibleTiles = map.GetFieldOfView(origin, range);
        return Enumerable.Range(0, map.Height)
                         .Select(y => string.Concat(Enumerable.Range(0, map.Width).Select(x => !visibleTiles.Contains(new Point(x, y)) ? '?' : map.GetTile(x, y).BlocksVision() ? '#' : '.')))
                         .ToArray();
    }

    [Fact]
    public void ClosedRoom_ShowsTheWholeRoomAndItsWallsOnly()
    {
        (TileMap map, Point origin) = Parse(".......",
                                            ".#####.",
                                            ".#@..#.",
                                            ".#...#.",
                                            ".#####.",
                                            ".......");

        Assert.Equal(new[] { "???????",
                             "?#####?",
                             "?#...#?",
                             "?#...#?",
                             "?#####?",
                             "???????" }, Draw(map, origin, 10));
    }

    [Fact]
    public void Pillar_HidesWhatIsBehindIt()
    {
        (TileMap map, Point origin) = Parse(".......",
                                            "@..#...",
                                            ".......");

        Assert.Equal(new[] { ".......",
                             "...#???",
                             "......." }, Draw(map, origin, 10));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(6)]
    public void OpenSpace_ShowsACircleWithTheRangeAsRadius(int range)
    {
        TileMap map = new TileMap(new Tile[21, 21]);
        Point origin = new Point(10, 10);

        HashSet<Point> visibleTiles = map.GetFieldOfView(origin, range);

        Assert.Contains(origin + new Point(range, 0), visibleTiles);
        Assert.Contains(origin - new Point(0, range), visibleTiles);
        Assert.DoesNotContain(origin + new Point(range + 1, 0), visibleTiles);
        Assert.DoesNotContain(origin - new Point(0, range + 1), visibleTiles);
        IEnumerable<Point> expected = Enumerable.Range(0, 21 * 21).Select(i => new Point(i % 21, i / 21)).Where(x => ConsoleRoguelike.Shared.PointExtensions.Distance(x, origin) < range + 0.5);
        Assert.Equal(expected.ToHashSet(), visibleTiles);
    }

    [Fact]
    public void RangeOne_ShowsEveryAdjacentTile()
    {
        TileMap map = new TileMap(new Tile[5, 5]);

        Assert.Equal(9, map.GetFieldOfView(new Point(2, 2), 1).Count);
    }

    [Fact]
    public void MapCorner_OnlyContainsTilesInsideTheMap()
    {
        TileMap map = new TileMap(new Tile[4, 4]);

        HashSet<Point> visibleTiles = map.GetFieldOfView(new Point(0, 0), 10);

        Assert.Equal(16, visibleTiles.Count);
        Assert.DoesNotContain(visibleTiles, x => map.IsOutOfBounds(x));
    }

    [Fact]
    public void Door_BlocksTheViewFromOutsideButNotFromTheDoorway()
    {
        Tile[,] tiles = new Tile[7, 1];
        Point door = new Point(3, 0);
        tiles[door.X, door.Y] = Tile.Door;
        TileMap map = new TileMap(tiles);

        HashSet<Point> fromOutside = map.GetFieldOfView(new Point(0, 0), 10);
        HashSet<Point> fromTheDoorway = map.GetFieldOfView(door, 10);

        Assert.Contains(door, fromOutside);
        Assert.DoesNotContain(new Point(4, 0), fromOutside);
        Assert.Equal(7, fromTheDoorway.Count);
    }

    [Fact]
    public void InhabitantThatBlocksVision_HidesWhatIsBehindIt()
    {
        TileMap map = new TileMap(new Tile[7, 1]);
        map.AddInhabitant(new VisionBlockingInhabitant(), new Point(3, 0));
        map.AddInhabitant(new TestCreature(), new Point(1, 0));

        HashSet<Point> visibleTiles = map.GetFieldOfView(new Point(0, 0), 10);

        Assert.Equal(new[] { 0, 1, 2, 3 }, visibleTiles.Select(x => x.X).OrderBy(x => x));
    }

    [Fact]
    public void RandomMaps_AreSymmetricBetweenSeeThroughTiles()
    {
        const int size = 15;
        Random random = new Random(1234);

        for (int i = 0; i < 20; i++)
        {
            Tile[,] tiles = new Tile[size, size];
            List<Point> floor = new List<Point>();
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    tiles[x, y] = random.Next(100) < 25 ? Tile.StoneWall : Tile.StoneFloor;
                    if (!tiles[x, y].BlocksVision())
                        floor.Add(new Point(x, y));
                }
            }
            TileMap map = new TileMap(tiles);
            Dictionary<Point, HashSet<Point>> views = floor.ToDictionary(x => x, x => map.GetFieldOfView(x, 6));

            Assert.All(floor, origin => Assert.All(views[origin].Where(x => views.ContainsKey(x)), target => Assert.Contains(origin, views[target])));
        }
    }
}
