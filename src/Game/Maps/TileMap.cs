using AStar;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps.MapObjects;

namespace ConsoleRoguelike.GameRules.Maps;

public class TileMap
{
    private readonly Random _random = new Random();
    private readonly TileMapPathfinder _tileMapPathfinder;
    public Tile[,] Tiles { get; private set; }
    public List<MapObject<TileInhabitant>> Inhabitants { get; private set; }
    public List<MapObject<Item>> Items { get; private set; }

    public TileMap(Tile[,] tiles, List<MapObject<TileInhabitant>> characters, List<MapObject<Item>> items)
    {
        Tiles = tiles ?? throw new ArgumentNullException(nameof(tiles));
        Inhabitants = characters ?? throw new ArgumentNullException(nameof(characters));
        Items = items ?? throw new ArgumentNullException(nameof(items));
        _tileMapPathfinder = new TileMapPathfinder(this);
    }

    public int Width => Tiles.GetLength(0);
    public int Height => Tiles.GetLength(1);

    public Point GetRandomTilePosition(Func<Tile, bool> predicate)
    {
        int tries = 0;

        while (tries < 1000)
        {
            Point position = new Point(_random.Next(0, Width), _random.Next(0, Height));
            if (predicate.Invoke(Tiles[position.X, position.Y]))
                return position;
            tries++;
        }

        return Point.None;
    }

    public Point GetInhabitantPosition(TileInhabitant inhabitant)
    {
        return Inhabitants.Single(x => x.Object.Id == inhabitant.Id).Position;
    }

    public TileInhabitant GetInhabitantAt(Point position)
    {
        return Inhabitants.SingleOrDefault(x => x.Position.Equals(position))?.Object;
    }

    public List<Point> FindPath(Point origin, Point destination)
    {
        return _tileMapPathfinder.FindPath(origin, destination, Tiles);
    }

    public void MoveInhabitant(TileInhabitant inhabitant, Point delta)
    {
        MapObject<TileInhabitant> inhabitantMapObject = Inhabitants.Single(x => x.Object.Id == inhabitant.Id);
        Point newPosition = inhabitantMapObject.Position + delta;

        if (IsOutOfBounds(newPosition))
            return;

        inhabitantMapObject.Move(delta.X, delta.Y);
    }

    public bool IsOccupied(Point point)
    {
        return Inhabitants.Any(x => x.Position.Equals(point));
    }

    public bool IsOccupied(int col, int row)
    {
        return Inhabitants.Any(x => x.Position.X == col && x.Position.Y == row);
    }

    public Tile GetTile(int col, int row)
    {
        return Tiles[col, row];
    }

    public Tile GetTile(Point position)
    {
        return Tiles[position.X, position.Y];
    }

    public bool IsOutOfBounds(Point point)
    {
        return point.X < 0 || point.Y < 0 || point.X >= Width || point.Y >= Height;
    }

    public void AddInhabitant(TileInhabitant inhabitant, Point position)
    {
        if (Inhabitants.Any(x => x.Position.Equals(position)))
            throw new Exception("Tried to add a character in an occupied Tile");

        if (Inhabitants.Any(x => x.Object.Id.Equals(inhabitant.Id)))
            throw new Exception("Tried to add an already existing character in Map");

        Inhabitants.Add(new BaseMapObject<TileInhabitant>(position, inhabitant));
    }

    public void RemoveInhabitant(TileInhabitant inhabitant)
    {
        MapObject<TileInhabitant> inhabitantMapObject = Inhabitants.Single(x => x.Object.Id == inhabitant.Id);
        Inhabitants.Remove(inhabitantMapObject);
    }

    public void AddItem(Item item, Point position)
    {
        if (Items.Any(x => x.Position.Equals(position)))
            throw new Exception("Tried to add a character in an occupied Tile");

        if (Items.Any(x => x.Object.Id.Equals(item.Id)))
            throw new Exception("Tried to add an already existing character in Map");

        Items.Add(new BaseMapObject<Item>(position, item));
    }
}