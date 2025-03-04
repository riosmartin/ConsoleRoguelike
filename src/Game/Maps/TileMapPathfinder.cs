using AStar;
using AStar.Options;

namespace ConsoleRoguelike.GameRules.Maps;

public class TileMapPathfinder
{
    private readonly TileMap _tileMap;
    private readonly PathFinderOptions _pathfinderOptions = new PathFinderOptions
    {
        PunishChangeDirection = false,
        UseDiagonals = false,
    };

    public TileMapPathfinder(TileMap tileMap)
    {
        _tileMap = tileMap;
    }

    private short TileToWorldValue(int col, int row)
    {
        return (short)(_tileMap.GetTile(col, row).IsWalkable() && !_tileMap.IsOccupied(col, row) ? 1 : 0);
    }

    private WorldGrid MapTilesToWorldGrid(Tile[,] tiles)
    {
        short[,] worldArray = new short[tiles.GetLength(0), tiles.GetLength(1)];
        for (int col = 0; col < tiles.GetLength(0); col++)
        {
            for (int row = 0; row < tiles.GetLength(1); row++)
            {
                worldArray[col, row] = TileToWorldValue(col, row);
            }
        }
        return new WorldGrid(worldArray);
    }

    public List<Point> FindPath(Point origin, Point destination, Tile[,] tiles)
    {
        WorldGrid worldGrid = MapTilesToWorldGrid(tiles);
        //We mark the destination Tile as Empty because the AStar pathfinding library
        //fails to find a path if the destination tile is occupied.
        worldGrid[destination.X, destination.Y] = 1;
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
