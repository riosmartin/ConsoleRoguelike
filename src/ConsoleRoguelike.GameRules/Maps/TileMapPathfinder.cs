using AStar;
using AStar.Options;

namespace ConsoleRoguelike.GameRules.Maps;

public class TileMapPathfinder
{
    //The library gives up at 2000 nodes by default, which isn't enough to cross a map around obstacles.
    private const int SearchLimit = 20000;
    private readonly TileMap _tileMap;
    private readonly PathFinderOptions _pathfinderOptions = new PathFinderOptions
    {
        PunishChangeDirection = false,
        UseDiagonals = false,
        SearchLimit = SearchLimit,
    };

    public TileMapPathfinder(TileMap tileMap)
    {
        _tileMap = tileMap;
    }

    private short TileToWorldValue(int col, int row)
    {
        return (short)(_tileMap.GetTile(col, row).IsWalkable() && !_tileMap.IsOccupied(col, row) ? 1 : 0);
    }

    private WorldGrid MapTilesToWorldGrid(Tile[,] tiles, Point areaTopLeftPoint)
    {
        short[,] worldArray = new short[tiles.GetLength(0), tiles.GetLength(1)];
        for (int col = 0; col < tiles.GetLength(0); col++)
        {
            for (int row = 0; row < tiles.GetLength(1); row++)
            {
                worldArray[col, row] = TileToWorldValue(col + areaTopLeftPoint.X, row + areaTopLeftPoint.Y);
            }
        }
        return new WorldGrid(worldArray);
    }

    public List<Point> FindPath(Point origin, Point destination, Tile[,] tiles, Point areaTopLeftPoint, bool avoidTransitions = false)
    {
        WorldGrid worldGrid = MapTilesToWorldGrid(tiles, areaTopLeftPoint);
        if (avoidTransitions)
        {
            Rectangle area = new Rectangle(areaTopLeftPoint.X, areaTopLeftPoint.Y, tiles.GetLength(0), tiles.GetLength(1));
            foreach (Point transition in _tileMap.Transitions.Keys.Where(x => area.Contains(x)).Select(x => x - areaTopLeftPoint))
            {
                worldGrid[transition.X, transition.Y] = 0;
            }
        }
        worldGrid[destination.X, destination.Y] = 1; //AStar pathfinding library requires destination marked as 1
        PathFinder pathfinder = new PathFinder(worldGrid, _pathfinderOptions);
        Position[] path = pathfinder.FindPath(new Position(origin.X, origin.Y), new Position(destination.X, destination.Y));

        List<Point> pathTiles = new List<Point>();
        for (int i = 1; i < path.Length; i++)
        {
            pathTiles.Add(new Point(path[i].Row, path[i].Column));
        }

        return pathTiles;
    }
}
