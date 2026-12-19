using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps.MapObjects;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Maps;

public class TileMap
{
    private readonly Random _random = new Random();
    private readonly TileMapPathfinder _tileMapPathfinder;
    private readonly TileMapFieldOfView _tileMapFieldOfView;
    private readonly TileVisibility[,] _visibility;
    private HashSet<Point> _visibleTiles = new HashSet<Point>();
    //How many inhabitants are on each occupied position. Kept when they are added, moved and removed, which only happens here,
    //so asking whether a position is taken doesn't look at every inhabitant.
    private readonly Dictionary<Point, int> _occupation = new Dictionary<Point, int>();
    public Guid Id { get; }
    public string NameId { get; set; } = "";
    public List<PopulationRule> PopulationRules { get; set; } = new();
    public List<Premises> Premises { get; set; } = new();
    public bool HasDaylight { get; set; }
    public bool IsWilderness { get; set; }
    public List<DepletedResource> DepletedResources { get; set; } = new();
    public List<Point> LitInterior { get; set; } = new();
    public Tile[,] Tiles { get; private set; }
    public Dictionary<Guid, MapObject<TileInhabitant>> Inhabitants { get; private set; }
    public Dictionary<Point, ItemContainer> ItemContainers { get; private set; }
    public Dictionary<Point, MapTransition> Transitions { get; private set; }
    public Dictionary<MapBorder, TileMap> BorderingMaps { get; private set; }

    /// <summary>
    /// Changes every time a tile changes, so what was computed from the tiles knows whether it is still valid.
    /// </summary>
    public int TerrainVersion { get; private set; }

    /// <summary>
    /// Changes every time the visibility of the tiles changes, whoever changed it.
    /// </summary>
    public int VisibilityVersion { get; private set; }

    public TileMap(Tile[,] tiles) : this(Guid.NewGuid(), tiles)
    {
        
    }

    public TileMap(Guid id, Tile[,] tiles) : this(id, tiles, new Dictionary<Guid, MapObject<TileInhabitant>>(), new Dictionary<Point, ItemContainer>())
    {

    }

    public TileMap(Tile[,] tiles, Dictionary<Guid, MapObject<TileInhabitant>> inhabitants, Dictionary<Point, ItemContainer> itemContainers)
        : this(Guid.NewGuid(), tiles, inhabitants, itemContainers)
    {

    }

    public TileMap(Guid id, Tile[,] tiles, Dictionary<Guid, MapObject<TileInhabitant>> inhabitants, Dictionary<Point, ItemContainer> itemContainers)
    {
        Id = id;
        Tiles = tiles ?? throw new ArgumentNullException(nameof(tiles));
        Inhabitants = inhabitants ?? throw new ArgumentNullException(nameof(inhabitants));
        ItemContainers = itemContainers ?? throw new ArgumentNullException(nameof(itemContainers));
        Transitions = new Dictionary<Point, MapTransition>();
        BorderingMaps = new Dictionary<MapBorder, TileMap>();
        _tileMapPathfinder = new TileMapPathfinder(this);
        _tileMapFieldOfView = new TileMapFieldOfView(this);
        _visibility = new TileVisibility[Width, Height];
        foreach (MapObject<TileInhabitant> inhabitant in Inhabitants.Values)
        {
            Occupy(inhabitant.Position);
        }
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
        TerrainVersion++;
    }

    public Point GetRandomAdjacentTile(Point tile)
    {
        List<Point> adjacentPoints = PointExtensions.NeighborDirections.Select(x => tile + x).ToList();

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
        if (!IsOccupied(position))
            return null;

        return Inhabitants.Values.SingleOrDefault(x => x.Position.Equals(position))?.Object;
    }

    public List<Point> FindPath(Point origin, Point destination, int extraAreaSize = 200, bool avoidTransitions = false)
    {
        Point scanAreaTopLeftPoint = new Point(Math.Max(Math.Min(origin.X, destination.X) - extraAreaSize, 0), Math.Max(Math.Min(origin.Y, destination.Y) - extraAreaSize, 0));
        Point scanAreaBottomRightPoint = new Point(Math.Min(Math.Max(origin.X, destination.X) + extraAreaSize, Width - 1), Math.Min(Math.Max(origin.Y, destination.Y) + extraAreaSize, Height - 1));

        Tile[,] area = GetArea(scanAreaTopLeftPoint, scanAreaBottomRightPoint);

        List<Point> path = _tileMapPathfinder.FindPath(origin - scanAreaTopLeftPoint, destination - scanAreaTopLeftPoint, area, scanAreaTopLeftPoint, avoidTransitions);

        return path.Select(x => new Point(x.X, x.Y) + scanAreaTopLeftPoint).ToList();
    }

    public HashSet<Point> GetFieldOfView(Point origin, int range)
    {
        return _tileMapFieldOfView.GetVisibleTiles(origin, range);
    }

    /// <summary>
    /// Sets the tiles the player sees now. The ones that were visible before and aren't anymore become explored.
    /// </summary>
    public void SetVisibleTiles(HashSet<Point> visibleTiles)
    {
        foreach (Point position in _visibleTiles)
        {
            _visibility[position.X, position.Y] = TileVisibility.Explored;
        }

        foreach (Point position in visibleTiles)
        {
            _visibility[position.X, position.Y] = TileVisibility.Visible;
        }

        _visibleTiles = visibleTiles;
        VisibilityVersion++;
    }

    /// <summary>
    /// Makes the tiles known: the ones never seen become explored, and the others stay as they are.
    /// </summary>
    public void Explore(IEnumerable<Point> positions)
    {
        foreach (Point position in positions)
        {
            if (_visibility[position.X, position.Y] is TileVisibility.Hidden)
                _visibility[position.X, position.Y] = TileVisibility.Explored;
        }
        VisibilityVersion++;
    }

    /// <summary>
    /// The tiles the player sees now.
    /// </summary>
    public IReadOnlyCollection<Point> VisibleTiles => _visibleTiles;

    /// <summary>
    /// Sets the visibility of every tile as it was captured, and which ones are seen now.
    /// </summary>
    public void RestoreVisibility(TileVisibility[,] visibility, HashSet<Point> visibleTiles)
    {
        if (visibility.GetLength(0) != Width || visibility.GetLength(1) != Height)
            throw new ArgumentException("The visibility grid must have the size of the map", nameof(visibility));

        Array.Copy(visibility, _visibility, visibility.Length);
        _visibleTiles = new HashSet<Point>(visibleTiles);
        VisibilityVersion++;
    }

    public TileVisibility GetVisibility(Point position)
    {
        return IsOutOfBounds(position) ? TileVisibility.Hidden : _visibility[position.X, position.Y];
    }

    /// <summary>
    /// Whether the player knows that the inhabitant is at the position: anything in a visible tile,
    /// and in explored tiles only what can't move away (signposts, trade stands...).
    /// </summary>
    public bool IsInhabitantKnown(TileInhabitant inhabitant, Point position)
    {
        return GetVisibility(position) switch
        {
            TileVisibility.Visible => true,
            TileVisibility.Explored => inhabitant is not Character,
            _ => false,
        };
    }

    public TileInhabitant GetKnownInhabitantAt(Point position)
    {
        TileInhabitant inhabitant = GetInhabitantAt(position);
        return inhabitant is not null && IsInhabitantKnown(inhabitant, position) ? inhabitant : null;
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

        MapObject<TileInhabitant> mapObject = Inhabitants[inhabitant.Id];
        Vacate(mapObject.Position);
        mapObject.Move(newPosition);
        Occupy(newPosition);
    }

    public bool IsOccupied(Point point)
    {
        return _occupation.ContainsKey(point);
    }

    public bool IsOccupied(int col, int row)
    {
        return IsOccupied(new Point(col, row));
    }

    private void Occupy(Point position)
    {
        _occupation[position] = _occupation.GetValueOrDefault(position) + 1;
    }

    private void Vacate(Point position)
    {
        int count = _occupation[position] - 1;
        if (count == 0)
            _occupation.Remove(position);
        else
            _occupation[position] = count;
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

    public bool IsWalkable(Point position)
    {
        return !IsOutOfBounds(position) && GetTile(position).IsWalkable();
    }

    public void AddTransition(Point position, MapTransition transition)
    {
        if (!IsWalkable(position))
            throw new Exception("Tried to add a transition in a tile that can't be walked on");

        if (Transitions.ContainsKey(position))
            throw new Exception("Tried to add a transition in a tile that already has one");

        Transitions.Add(position, transition);
    }

    public MapTransition GetTransitionAt(Point position)
    {
        if (!Transitions.ContainsKey(position))
            return null;

        return Transitions[position];
    }

    /// <summary>
    /// Connects a border with the opposite border of another map, in both ways. The player goes from one to the other by walking out of the map.
    /// </summary>
    public void ConnectBorder(MapBorder border, TileMap map)
    {
        bool isHorizontalBorder = border is MapBorder.North or MapBorder.South;
        if (isHorizontalBorder ? Width != map.Width : Height != map.Height)
            throw new Exception("Tried to connect map borders of different sizes");

        if (BorderingMaps.ContainsKey(border) || map.BorderingMaps.ContainsKey(border.GetOpposite()))
            throw new Exception("Tried to connect a map border that is already connected");

        BorderingMaps.Add(border, map);
        map.BorderingMaps.Add(border.GetOpposite(), this);
    }

    /// <summary>
    /// Where the player arrives when walking out of the map from the position, or null if it can't be left there:
    /// there isn't a map in that direction, the position is a corner, or the other side is blocked.
    /// </summary>
    public MapTransition GetBorderTransition(Point position, MapBorder border)
    {
        if (!BorderingMaps.ContainsKey(border) || IsOutOfBounds(position) || !IsOutOfBounds(position + border.GetDirection()) || IsCorner(position))
            return null;

        //Nobody can leave from a tile where nobody can stand, like a river's.
        if (!IsWalkable(position))
            return null;

        TileMap destinationMap = BorderingMaps[border];
        Point destinationPosition = border switch
        {
            MapBorder.North => new Point(position.X, destinationMap.Height - 1),
            MapBorder.East => new Point(0, position.Y),
            MapBorder.South => new Point(position.X, 0),
            MapBorder.West => new Point(destinationMap.Width - 1, position.Y),
            _ => throw new Exception("Invalid map border detected"),
        };

        return destinationMap.IsWalkable(destinationPosition) ? new MapTransition(destinationMap, destinationPosition) : null;
    }

    private bool IsCorner(Point position)
    {
        return (position.X == 0 || position.X == Width - 1) && (position.Y == 0 || position.Y == Height - 1);
    }

    /// <summary>
    /// The position itself if a character can be placed there. Otherwise, the closest tile (in walking distance)
    /// that is free and isn't a transition, or Point.None if there isn't any.
    /// </summary>
    public Point GetNearestFreePosition(Point position)
    {
        if (!IsOccupied(position))
            return position;

        return FindNearestPosition(position, x => !IsOccupied(x) && GetTransitionAt(x) is null, IsWalkable);
    }

    /// <summary>
    /// The closest free tile from which one step can't leave the map, without going through transitions to reach it.
    /// Without such a tile, the nearest free one (<see cref="GetNearestFreePosition"/>).
    /// </summary>
    public Point GetNearestFreePositionAwayFromExits(Point position)
    {
        Point nearestPosition = FindNearestPosition(position,
                                                    x => !IsOccupied(x) && GetTransitionAt(x) is null && !IsNextToExit(x),
                                                    x => IsWalkable(x) && GetTransitionAt(x) is null);

        return nearestPosition != Point.None ? nearestPosition : GetNearestFreePosition(position);
    }

    /// <summary>
    /// Whether one step from the position leaves the map, through an entrance or a border. A teleport doesn't leave it.
    /// </summary>
    public bool IsNextToExit(Point position)
    {
        return PointExtensions.OrthogonalDirections.Any(x => GetTransitionAt(position + x) is { } transition && transition.DestinationMap != this)
               || BorderingMaps.Keys.Any(x => GetBorderTransition(position, x) is not null);
    }

    private Point FindNearestPosition(Point origin, Func<Point, bool> isSuitable, Func<Point, bool> canGoThrough)
    {
        Queue<Point> pendingPositions = new Queue<Point>();
        HashSet<Point> visitedPositions = new HashSet<Point> { origin };
        pendingPositions.Enqueue(origin);

        while (pendingPositions.Any())
        {
            Point currentPosition = pendingPositions.Dequeue();
            if (isSuitable(currentPosition))
                return currentPosition;

            foreach (Point direction in PointExtensions.OrthogonalDirections)
            {
                Point neighbor = currentPosition + direction;
                if (canGoThrough(neighbor) && visitedPositions.Add(neighbor))
                    pendingPositions.Enqueue(neighbor);
            }
        }

        return Point.None;
    }

    public void AddInhabitant(TileInhabitant inhabitant, Point position)
    {
        if (IsOccupied(position))
            throw new Exception("Tried to add a character in an occupied Tile");

        if (Inhabitants.ContainsKey(inhabitant.Id))
            throw new Exception("Tried to add an already existing character in Map");

        Inhabitants.Add(inhabitant.Id, new BaseMapObject<TileInhabitant>(position, inhabitant));
        Occupy(position);
    }

    public void RemoveInhabitant(TileInhabitant inhabitant)
    {
        if (Inhabitants.Remove(inhabitant.Id, out MapObject<TileInhabitant> mapObject))
            Vacate(mapObject.Position);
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
