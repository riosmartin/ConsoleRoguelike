using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Worlds;

public class WorldLighting
{
    private TileMap _map;
    private int _terrainVersion = -1;
    private bool _night;
    private List<(Point Position, int Radius)> _staticSources = new();
    private List<(Point Position, int Radius)> _sources = new();
    private List<Point> _blockers = new();
    private HashSet<Point> _interior = new();
    private HashSet<Point> _illuminated = new();

    public int Version { get; private set; }

    public void Refresh(TileMap map, bool daylight)
    {
        bool night = map.HasDaylight && !daylight;
        bool terrainChanged = _map != map || _terrainVersion != map.TerrainVersion;
        if (!night)
        {
            if (_night || _map != map)
                Version++;
            _map = map;
            _night = false;
            _terrainVersion = -1;
            return;
        }

        if (terrainChanged || !_night)
        {
            _staticSources = new();
            for (int y = 0; y < map.Height; y++)
            for (int x = 0; x < map.Width; x++)
            {
                Point position = new(x, y);
                if (map.GetTile(position) == Tile.LampPost)
                    _staticSources.Add((position, 1));
                else if (map.GetTile(position) == Tile.Hearth)
                    _staticSources.Add((position, 3));
            }
            _interior = map.LitInterior.ToHashSet();
        }

        List<(Point Position, int Radius)> sources = new(_staticSources);
        foreach (var inhabitant in map.Inhabitants.Values)
        {
            int radius = inhabitant.Object is LightSource source ? source.LightRadius : 0;
            if (inhabitant.Object is Equipper equipper && equipper.GetEquipment(BodyPart.OffHand) is LightSource equipped)
                radius = Math.Max(radius, equipped.LightRadius);
            if (radius > 0)
                sources.Add((inhabitant.Position, radius));
        }
        List<Point> blockers = map.Inhabitants.Values.Where(x => x.Object.BlocksVision).Select(x => x.Position).ToList();
        if (!terrainChanged && _night && sources.SequenceEqual(_sources) && blockers.SequenceEqual(_blockers))
            return;

        _map = map;
        _night = true;
        _terrainVersion = map.TerrainVersion;
        _sources = sources;
        _blockers = blockers;
        _illuminated = new();
        foreach (var source in sources)
            _illuminated.UnionWith(map.GetFieldOfView(source.Position, source.Radius));
        Version++;
    }

    public TileLighting At(Point position)
    {
        if (!_night || _interior.Contains(position))
            return TileLighting.Daylight;
        return _illuminated.Contains(position) ? TileLighting.Artificial : TileLighting.Darkness;
    }

    public HashSet<Point> VisibleTiles(TileMap map, Point position, int range)
    {
        HashSet<Point> tiles = map.GetFieldOfView(position, range);
        if (!_night)
            return tiles;
        int darkRange = Math.Max(1, range - 2);
        tiles.RemoveWhere(tile => At(tile) == TileLighting.Darkness &&
            (tile.X - position.X) * (tile.X - position.X) + (tile.Y - position.Y) * (tile.Y - position.Y) > darkRange * (darkRange + 1));
        return tiles;
    }
}
