using ConsoleRoguelike.Application.Screens.Main;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

internal class ProjectileFlightPresentation
{
    private readonly IReadOnlyList<Point> _path;
    private readonly int _glyph;
    private readonly Color _color;
    private MapScreen _map;
    private TimeSpan _elapsed;
    private int _cell;

    public ProjectileFlightPresentation(IReadOnlyList<Point> path, int glyph, Color color)
    {
        _path = path;
        _glyph = glyph;
        _color = color;
    }

    public bool Ended => _cell >= _path.Count;

    public void Start(MapScreen map)
    {
        _map = map;
        if (!_path.Any(position => map.IsTileVisible(position) && !map.IsOutOfScreen(map.WorldToScreenPosition(position))))
            _cell = _path.Count;
        Draw();
    }

    public void Update(TimeSpan delta)
    {
        if (Ended)
            return;
        _elapsed += delta;
        _cell = (int)(_elapsed.TotalMilliseconds / 65);
        Draw();
    }

    public void Dispose() => _map.ClearProjectileAnimation();

    private void Draw()
    {
        if (!Ended)
            _map.DrawProjectileAnimation(_path[_cell], _glyph, _color);
    }
}
