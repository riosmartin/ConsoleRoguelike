using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Demo.Worlds.MapGenerators;

/// <summary>
/// A castle of many rooms connected by hallways. The map is split recursively, alternating the direction, and each split line
/// becomes a hallway that ends at the hallway of the previous split. So all of them are connected and every room has one next to it.
/// </summary>
public class CastleMapGenerator : BaseMapGenerator
{
    //Room sizes include their walls.
    private const int MinimumRoomWidth = 8;
    private const int MinimumRoomHeight = 6;
    private const int WideHallwayDepth = 2;
    private const int EarlyStopDepth = 4;
    private const double EarlyStopChance = 0.2;
    private const double SecondDoorChance = 0.5;
    private const int MinimumHallWidth = 11;
    private const int MinimumHallHeight = 9;
    private const int HorizontalPillarSpacing = 4;
    private const int VerticalPillarSpacing = 3;
    private const int TilesPerExpectedRoom = 330;
    private const int MaxAttempts = 20;

    private List<Rectangle> _rooms;
    private List<Rectangle> _hallways;

    public CastleMapGenerator(int width, int height, Random random) : base(width, height, random, new Point(30, 20))
    {

    }

    protected override Tile FillingTile => Tile.StoneWall;

    protected override void Build()
    {
        CreateLayout();

        foreach (Rectangle hallway in _hallways)
        {
            FillArea(hallway, Tile.StonePath);
        }

        foreach (Rectangle room in _rooms)
        {
            FillArea(room.Expand(-1, -1), Tile.TiledFloor);
            AddDoors(room);

            if (room.Width >= MinimumHallWidth && room.Height >= MinimumHallHeight)
                AddPillars(room);
        }
    }

    //An unlucky split can leave very few rooms, so the layout with most rooms is kept when none has enough.
    private void CreateLayout()
    {
        List<Rectangle> bestRooms = new List<Rectangle>();
        List<Rectangle> bestHallways = new List<Rectangle>();

        for (int i = 0; i < MaxAttempts && bestRooms.Count < _width * _height / TilesPerExpectedRoom; i++)
        {
            _rooms = new List<Rectangle>();
            _hallways = new List<Rectangle>();
            Split(new Rectangle(1, 1, _width - 2, _height - 2), true, 0);

            if (_rooms.Count > bestRooms.Count)
            {
                bestRooms = _rooms;
                bestHallways = _hallways;
            }
        }

        _rooms = bestRooms;
        _hallways = bestHallways;
    }

    private void Split(Rectangle area, bool isVertical, int depth)
    {
        int hallwaySize = depth < WideHallwayDepth ? 2 : 1;
        int minimumSize = isVertical ? MinimumRoomWidth : MinimumRoomHeight;
        int size = isVertical ? area.Width : area.Height;

        if (size < 2 * minimumSize + hallwaySize || (depth >= EarlyStopDepth && Chance(EarlyStopChance)))
        {
            _rooms.Add(area);
            return;
        }

        int firstSize = RandomInt(minimumSize, size - minimumSize - hallwaySize);
        int secondSize = size - firstSize - hallwaySize;

        if (isVertical)
        {
            _hallways.Add(new Rectangle(area.X + firstSize, area.Y, hallwaySize, area.Height));
            Split(new Rectangle(area.X, area.Y, firstSize, area.Height), false, depth + 1);
            Split(new Rectangle(area.X + firstSize + hallwaySize, area.Y, secondSize, area.Height), false, depth + 1);
        }
        else
        {
            _hallways.Add(new Rectangle(area.X, area.Y + firstSize, area.Width, hallwaySize));
            Split(new Rectangle(area.X, area.Y, area.Width, firstSize), true, depth + 1);
            Split(new Rectangle(area.X, area.Y + firstSize + hallwaySize, area.Width, secondSize), true, depth + 1);
        }
    }

    private void AddDoors(Rectangle room)
    {
        int doorCount = Chance(SecondDoorChance) ? 2 : 1;

        foreach (List<Point> positions in Shuffle(GetDoorPositionsBySide(room).Where(x => x.Any())).Take(doorCount))
        {
            SetTile(positions[_random.Next(positions.Count)], Tile.Door);
        }
    }

    //The walls of each side of the room, without its corners, that have a hallway behind.
    private List<List<Point>> GetDoorPositionsBySide(Rectangle room)
    {
        IEnumerable<int> columns = Enumerable.Range(room.X + 1, room.Width - 2);
        IEnumerable<int> rows = Enumerable.Range(room.Y + 1, room.Height - 2);

        return new List<List<Point>>
        {
            columns.Select(x => new Point(x, room.MinExtentY)).Where(x => IsHallway(x + new Point(0, -1))).ToList(),
            columns.Select(x => new Point(x, room.MaxExtentY)).Where(x => IsHallway(x + new Point(0, 1))).ToList(),
            rows.Select(y => new Point(room.MinExtentX, y)).Where(x => IsHallway(x + new Point(-1, 0))).ToList(),
            rows.Select(y => new Point(room.MaxExtentX, y)).Where(x => IsHallway(x + new Point(1, 0))).ToList(),
        };
    }

    private bool IsHallway(Point position)
    {
        return GetTile(position) is Tile.StonePath;
    }

    //Pillars are separated from each other and from the walls, so they never block the way.
    private void AddPillars(Rectangle room)
    {
        foreach (int column in GetPillarCoordinates(room.X + 1, room.Width - 2, HorizontalPillarSpacing))
        {
            foreach (int row in GetPillarCoordinates(room.Y + 1, room.Height - 2, VerticalPillarSpacing))
            {
                SetTile(new Point(column, row), Tile.StoneWall);
            }
        }
    }

    private static IEnumerable<int> GetPillarCoordinates(int start, int size, int spacing)
    {
        const int wallMargin = 2;
        int count = (size - 1 - 2 * wallMargin) / spacing + 1;
        int offset = (size - 1 - (count - 1) * spacing) / 2;

        return Enumerable.Range(0, count).Select(x => start + offset + x * spacing);
    }
}
