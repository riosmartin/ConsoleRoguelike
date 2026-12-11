using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps.MapObjects;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Maps;

public class TileMap
{
    private readonly Random _random = new Random();
    private readonly TileMapPathfinder _tileMapPathfinder;
    public Tile[,] Tiles { get; private set; }
    public Dictionary<Guid, MapObject<TileInhabitant>> Inhabitants { get; private set; }
    public Dictionary<Point, ItemContainer> ItemContainers { get; private set; }

    public TileMap(Tile[,] tiles) : this(tiles, new Dictionary <Guid, MapObject<TileInhabitant>>() , new Dictionary<Point, ItemContainer>())
    {
        
    }

    public TileMap(Tile[,] tiles, Dictionary<Guid, MapObject<TileInhabitant>> inhabitants, Dictionary<Point, ItemContainer> itemContainers)
    {
        Tiles = tiles ?? throw new ArgumentNullException(nameof(tiles));
        Inhabitants = inhabitants ?? throw new ArgumentNullException(nameof(inhabitants));
        ItemContainers = itemContainers ?? throw new ArgumentNullException(nameof(itemContainers));
        _tileMapPathfinder = new TileMapPathfinder(this);
    }

    public int Width => Tiles.GetLength(0);
    public int Height => Tiles.GetLength(1);

    public bool InhabitantExists(TileInhabitant inhabitant)
    {
        return Inhabitants.ContainsKey(inhabitant.Id);
    }

    public void SetTile(int x, int y, Tile newTile)
    {
        Tiles[x, y] = newTile;
    }

    public Point GetRandomAdjacentTile(Point tile)
    {
        List<Point> adjacentPoints = new List<Point>();

        adjacentPoints.Add(tile + new Point(1, 0));
        adjacentPoints.Add(tile + new Point(1, 1));
        adjacentPoints.Add(tile + new Point(1, -1));
        adjacentPoints.Add(tile + new Point(0, 1));
        adjacentPoints.Add(tile + new Point(0, -1));
        adjacentPoints.Add(tile + new Point(-1, 0));
        adjacentPoints.Add(tile + new Point(-1, 1));
        adjacentPoints.Add(tile + new Point(-1, -1));

        adjacentPoints.RemoveAll(x => IsOutOfBounds(x));

        return adjacentPoints.Random();
    }

    public Point GetRandomTilePosition(Func<Tile, bool> predicate, Func<Point, bool> positionPredicate = null)
    {
        int tries = 0;

        while (tries < 1000)
        {
            Point position = new Point(_random.Next(0, Width), _random.Next(0, Height));
            if (predicate.Invoke(Tiles[position.X, position.Y]) && (positionPredicate is null || positionPredicate.Invoke(position)))
            {
                return position;
            }
                
            tries++;
        }

        return Point.None;
    }

    public Point GetInhabitantPosition(TileInhabitant inhabitant)
    {
        return Inhabitants[inhabitant.Id].Position;
    }

    public TileInhabitant GetInhabitantAt(Point position)
    {
        return Inhabitants.Values.SingleOrDefault(x => x.Position.Equals(position))?.Object;
    }

    public List<Point> FindPath(Point origin, Point destination, int extraAreaSize = 200)
    {
        Point scanAreaTopLeftPoint = new Point(Math.Max(Math.Min(origin.X, destination.X) - extraAreaSize, 0), Math.Max(Math.Min(origin.Y, destination.Y) - extraAreaSize, 0));
        Point scanAreaBottomRightPoint = new Point(Math.Min(Math.Max(origin.X, destination.X) + extraAreaSize, Width - 1), Math.Min(Math.Max(origin.Y, destination.Y) + extraAreaSize, Height - 1));

        Tile[,] area = GetArea(scanAreaTopLeftPoint, scanAreaBottomRightPoint);

        List<Point> path = _tileMapPathfinder.FindPath(origin - scanAreaTopLeftPoint, destination - scanAreaTopLeftPoint, area, scanAreaTopLeftPoint);

        return path.Select(x => new Point(x.X, x.Y) + scanAreaTopLeftPoint).ToList();
    }

    private Tile[,] GetArea(Point upperLeftPoint, Point lowerRightPoint)
    {
        int areaWidth = lowerRightPoint.X - upperLeftPoint.X + 1;
        int areaHeight = lowerRightPoint.Y - upperLeftPoint.Y + 1;
        Tile[,] area = new Tile[areaWidth, areaHeight];

        for (int x = 0; x < areaWidth; x++)
        {
            for (int y = 0; y < areaHeight; y++)
            {
                area[x, y] = Tiles[upperLeftPoint.X + x, upperLeftPoint.Y + y];
            }
        }

        return area;
    }

    public void MoveInhabitant(TileInhabitant inhabitant, Point newPosition)
    {
        if (IsOutOfBounds(newPosition))
            return;

        Inhabitants[inhabitant.Id].Move(newPosition);
    }

    public bool IsOccupied(Point point)
    {
        return Inhabitants.Values.Any(x => x.Position.Equals(point));
    }

    public bool IsOccupied(int col, int row)
    {
        return Inhabitants.Values.Any(x => x.Position.X == col && x.Position.Y == row);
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
        if (Inhabitants.Values.Any(x => x.Position.Equals(position)))
            throw new Exception("Tried to add a character in an occupied Tile");

        if (Inhabitants.ContainsKey(inhabitant.Id))
            throw new Exception("Tried to add an already existing character in Map");

        Inhabitants.Add(inhabitant.Id, new BaseMapObject<TileInhabitant>(position, inhabitant));
    }

    public void RemoveInhabitant(TileInhabitant inhabitant)
    {
        Inhabitants.Remove(inhabitant.Id);
    }

    public void AddItem(Item item, Point position, EventBag eventBag)
    {
        TileInhabitant inhabitant = GetInhabitantAt(position);
        if (inhabitant is not null && !inhabitant.AllowsItemBeneath)
            throw new Exception("Can't add items beneath an inhabitant that does not allow items beneath");

        if (!ItemContainers.ContainsKey(position))
        {
            ItemContainers.Add(position, new ItemContainer());
            eventBag.AddEvent(new ItemContainerAddedToMapEvent(this, position, ItemContainers[position]));
        }

        ItemContainers[position].AddItem(item);
    }

    public void RemoveItem(Item item, Point position, EventBag eventBag)
    {
        ItemContainers[position].RemoveItem(item);
        if (ItemContainers[position].Count() == 0)
        {
            ItemContainers.Remove(position);
            eventBag.AddEvent(new ItemContainerRemovedFromMapEvent(this, position));
        }
    }

    public ItemContainer GetItemContainerAt(Point position)
    {
        if (!ItemContainers.ContainsKey(position))
            return null;

        return ItemContainers[position];
    }
}