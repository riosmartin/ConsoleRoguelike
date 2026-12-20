using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Application.Presentation.Identities.Players;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Maps.MapObjects;
using ConsoleRoguelike.Multiplayer.Server;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main;

public class MapScreen : MarginContainer
{
    public delegate void OnTileMouseNotification(Point point);
    public event OnTileMouseNotification OnTileMouseOver;
    public event OnTileMouseNotification OnTileClicked;
    
    private static readonly TimeSpan _tileFrameDuration = TimeSpan.FromMilliseconds(400);
    private static readonly ColoredGlyph _itemContainerGlyph = new ColoredGlyph(Color.Yellow, Color.Transparent, 248);
    private static readonly ColoredGlyph _emptyGlyph = new ColoredGlyph(Color.Transparent, Color.Transparent, 0);
    private TileMap _map;
    private readonly GameSession _session;
    private readonly PlayerCharacter _hero;
    private readonly ScreenSurface _tileMapScreen;
    private readonly ScreenSurface _charactersScreen;
    private readonly ScreenSurface _itemContainersScreen;
    private readonly ScreenSurface _projectileScreen;
    private readonly ScreenSurface _projectileAnimationScreen;
    private Point _cameraOrigin;
    private Point _cameraSize;
    private Dictionary<Guid, MapObject<TileInhabitant>> _inhabitants;
    private Dictionary<Point,ItemContainer> _itemContainers;
    private readonly List<(Point Cell, TileIdentity Identity, TileLighting Lighting)> _animatedCells = new();
    private TimeSpan _animationTime;
    private int _tileFrame;
    private Dictionary<Point, Guid> _occupants;
    private readonly Dictionary<Point, TimeSpan> _occupantChanges = new Dictionary<Point, TimeSpan>();
    private Point? _hoveredCell;
    //What the terrain was last drawn from: while it is the same, drawing it again would give the same cells.
    private (TileMap Map, Point Origin, Point Size, int TerrainVersion, int VisibilityVersion, int LightingVersion)? _drawnTerrain;

    public int CameraZoom { get; private set; }

    //A part of the tick at the current speed: a fixed time would make moving targets impossible to click with faster ticks.
    private TimeSpan OccupantJustChangedTime => GameServerSettings.DefaultTickIntervals[_session.World.Speed - GameSpeed.Fastest] * 0.4;

    /// <summary>
    /// The map's position under the mouse now, as the camera can move below a still one. Point.None over the empty area around
    /// a small map, and null while the mouse isn't over the map.
    /// </summary>
    public Point? HoveredPosition => _hoveredCell is Point cell ? GetMapPositionOrNone(cell) : null;

    /// <summary>
    /// Whether who is shown on the position's cell of the screen changed just now: too recently to be who the player meant to click.
    /// It goes by cell, as the camera also changes who is under a still mouse.
    /// </summary>
    public bool OccupantJustChanged(Point position)
    {
        return _occupantChanges.TryGetValue(WorldToScreenPosition(position), out TimeSpan changedAt)
               && _animationTime - changedAt < OccupantJustChangedTime;
    }

    private Point GetMapPositionOrNone(Point cell)
    {
        Point mapPosition = cell + _cameraOrigin;
        return _map.IsOutOfBounds(mapPosition) ? Point.None : mapPosition;
    }

    public MapScreen(TileMap map, GameSession session, int screenWidth, int screenHeight) : base(MapNames.Get(map), new ScreenSurface(screenWidth - 2, screenHeight - 2))
    {
        _map = map;
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _hero = session.Hero;
        LoadInhabitants(_map.Inhabitants);  
        LoadItemContainers(_map.ItemContainers);
        _tileMapScreen = new ScreenSurface(ContainedScreen.Width, ContainedScreen.Height);
        _charactersScreen = new ScreenSurface(ContainedScreen.Width, ContainedScreen.Height);
        _itemContainersScreen = new ScreenSurface(ContainedScreen.Width, ContainedScreen.Height);
        _projectileScreen = new ScreenSurface(ContainedScreen.Width, ContainedScreen.Height) { UseMouse = false };
        _projectileAnimationScreen = new ScreenSurface(ContainedScreen.Width, ContainedScreen.Height) { UseMouse = false };
        SetZoom(2);
        ContainedScreen.Children.Add(_tileMapScreen);
        ContainedScreen.Children.Add(_itemContainersScreen);
        ContainedScreen.Children.Add(_charactersScreen);
        ContainedScreen.Children.Add(_projectileScreen);
        ContainedScreen.Children.Add(_projectileAnimationScreen);
        _charactersScreen.UseMouse = false;
        _itemContainersScreen.UseMouse = false;
        _tileMapScreen.UseMouse = true;
        UseMouse = false;
        _tileMapScreen.MouseMove += OnMouseMoved;
        _tileMapScreen.MouseExit += OnMouseExit;
        _tileMapScreen.MouseButtonClicked += OnMouseButtonClicked;
    }

    public void ClearProjectilePath() => _projectileScreen.Fill(_emptyGlyph);
    public void ClearProjectileAnimation() => _projectileAnimationScreen.Fill(_emptyGlyph);

    public void DrawProjectileAnimation(Point position, int glyph, Color color)
    {
        ClearProjectileAnimation();
        Point cell = WorldToScreenPosition(position);
        if (!IsOutOfScreen(cell) && IsTileVisible(position))
            _projectileAnimationScreen.SetCellAppearance(cell.X, cell.Y, new ColoredGlyph(color, Color.Transparent, glyph));
    }

    public void DrawProjectilePath(IEnumerable<Point> path, Point? blocker = null, bool uncertain = false)
    {
        ClearProjectilePath();
        List<Point> visiblePath = path.Where(position => !IsOutOfScreen(WorldToScreenPosition(position)) && IsTileVisible(position)).ToList();
        for (int i = 0; i < visiblePath.Count; i++)
        {
            Point position = visiblePath[i];
            Point cell = WorldToScreenPosition(position);
            bool unknown = uncertain && i == visiblePath.Count - 1 && position != blocker;
            Color color = position == blocker ? Color.OrangeRed : unknown ? Color.Gray : Color.Cyan;
            int glyph = position == blocker ? 88 : unknown ? 63 : 250;
            _projectileScreen.SetCellAppearance(cell.X, cell.Y, new ColoredGlyph(color, Color.Transparent, glyph));
        }
    }

    public void ZoomIn()
    {
        if (CameraZoom == 1)
            SetZoom(2);
        else if (CameraZoom == 2)
            SetZoom(4);
    }

    public void ZoomOut()
    {
        if (CameraZoom == 4)
            SetZoom(2);
        else if (CameraZoom == 2)
            SetZoom(1);
    }

    private void SetZoom(int zoom)
    {
        CameraZoom = zoom;
        _tileMapScreen.Clear();
        _drawnTerrain = null;
        _charactersScreen.Clear();
        _itemContainersScreen.Clear();
        _tileMapScreen.FontSize = FontSize * zoom;
        _charactersScreen.FontSize = FontSize * zoom;
        _itemContainersScreen.FontSize = FontSize * zoom;
        _projectileScreen.FontSize = FontSize * zoom;
        _projectileAnimationScreen.FontSize = FontSize * zoom;
        ClearProjectileAnimation();
        ClearProjectilePath();
        _cameraSize = new Point(ContainedScreen.Width / zoom, ContainedScreen.Height / zoom);

        //The cells are as big as the zoom, so what was kept by cell means nothing now.
        _hoveredCell = null;
        _occupants = null;
        _occupantChanges.Clear();
        UpdateView();
    }

    public void AddItemContainer(Point position, ItemContainer itemContainer)
    {
        if (_itemContainers.ContainsKey(position))
            throw new Exception($"There is already an ItemContainer at position {position}");

        _itemContainers.Add(position, itemContainer);
    }

    public void RemoveItemContainer(Point position)
    {
        _itemContainers.Remove(position);
    }

    public void SetMap(TileMap map)
    {
        _map = map;
        SetTitle(MapNames.Get(map));
        LoadInhabitants(_map.Inhabitants);
        LoadItemContainers(_map.ItemContainers);
    }

    public void AddInhabitant(TileInhabitant inhabitant, Point position)
    {
        _inhabitants.Add(inhabitant.Id, new BaseMapObject<TileInhabitant>(position, inhabitant));
    }

    public void RemoveInhabitant(TileInhabitant inhabitant)
    {
        _inhabitants.Remove(inhabitant.Id);
    }

    public bool InhabitantExists(TileInhabitant inhabitant)
    {
        return _inhabitants.ContainsKey(inhabitant.Id);
    }

    public Point GetInhabitantPosition(TileInhabitant inhabitant)
    {
        return _inhabitants[inhabitant.Id].Position;
    }

    private void LoadInhabitants(Dictionary<Guid, MapObject<TileInhabitant>> inhabitants)
    {
        _inhabitants = new Dictionary<Guid, MapObject<TileInhabitant>>();
        foreach (KeyValuePair<Guid, MapObject<TileInhabitant>> inhabitant in inhabitants)
        {
            _inhabitants.Add(inhabitant.Key, new BaseMapObject<TileInhabitant>(inhabitant.Value.Position, inhabitant.Value.Object));
        }
    }

    private void LoadItemContainers(Dictionary<Point, ItemContainer> itemContainers)
    {
        _itemContainers = new Dictionary<Point, ItemContainer>();
        foreach (KeyValuePair<Point, ItemContainer> itemContainer in itemContainers)
        {
            _itemContainers.Add(itemContainer.Key, itemContainer.Value);
        }
    }

    public void MoveInhabitant(TileInhabitant inhabitant, Point newPosition)
    {
        _inhabitants[inhabitant.Id].Move(newPosition);
    }

    public Point WorldToScreenPosition(Point position)
    {
        return (position - _cameraOrigin);
    }

    public bool IsOutOfScreen(Point screenPosition)
    {
        return screenPosition.X < 0 || screenPosition.Y < 0 || screenPosition.X >= _cameraSize.X || screenPosition.Y >= _cameraSize.Y;
    }

    public bool IsTileVisible(Point position)
    {
        return _map.GetVisibility(position) is TileVisibility.Visible;
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);
        _animationTime += delta;
        int tileFrame = (int)(_animationTime.Ticks / _tileFrameDuration.Ticks);
        if (tileFrame == _tileFrame)
            return;

        _tileFrame = tileFrame;
        DrawAnimatedCells();
    }

    //Only the cells that were drawn animated, as the world can be ahead of what is shown while events are presented.
    private void DrawAnimatedCells()
    {
        foreach ((Point cell, TileIdentity identity, TileLighting lighting) in _animatedCells)
        {
            ApplyLighting(identity.GetGlyph(_tileFrame), lighting).CopyAppearanceTo(_tileMapScreen.Surface[cell]);
        }

        if (_animatedCells.Count > 0)
            _tileMapScreen.IsDirty = true;
    }

    public void DrawMap()
    {
        _animatedCells.Clear();
        for (int col = 0; col < _cameraSize.X; col++)
        {
            for (int row = 0; row < _cameraSize.Y; row++)
            {
                Point mapPosition = new Point(col, row) + _cameraOrigin;

                if (_map.IsOutOfBounds(mapPosition))
                {
                    GetOutsideGlyph(mapPosition).CopyAppearanceTo(_tileMapScreen.Surface[new Point(col, row)]);
                    continue;
                }

                if (_map.GetVisibility(mapPosition) is TileVisibility.Hidden)
                {
                    _emptyGlyph.CopyAppearanceTo(_tileMapScreen.Surface[new Point(col, row)]);
                    continue;
                }

                TileIdentity tileIdentity = GameIdentities.Instance.TileIdentityProvider.Get(_map.GetTile(mapPosition));
                bool isVisible = IsTileVisible(mapPosition);
                TileLighting lighting = _session.World.Lighting.At(mapPosition);
                if (isVisible && tileIdentity.IsAnimated)
                    _animatedCells.Add((new Point(col, row), tileIdentity, lighting));

                ColoredGlyph tileGlyph = isVisible ? tileIdentity.GetGlyph(_tileFrame) : tileIdentity.GetExploredGlyph();
                (isVisible ? ApplyLighting(tileGlyph, lighting) : tileGlyph).CopyAppearanceTo(_tileMapScreen.Surface[new Point(col, row)]);
            }
        }
    }

    //The cells outside the map are empty, except the ones where the player can walk out to a bordering map, which show an arrow.
    private ColoredGlyph GetOutsideGlyph(Point outsidePosition)
    {
        foreach (MapBorder border in _map.BorderingMaps.Keys)
        {
            Point borderPosition = outsidePosition - border.GetDirection();
            TileVisibility visibility = _map.GetVisibility(borderPosition);
            if (visibility is TileVisibility.Hidden || _map.GetBorderTransition(borderPosition, border) is null)
                continue;

            TileIdentity borderIdentity = GameIdentities.Instance.MapBorderIdentityProvider.Get(border);
            return visibility is TileVisibility.Visible ? ApplyLighting(borderIdentity.GetGlyph(), _session.World.Lighting.At(borderPosition)) : borderIdentity.GetExploredGlyph();
        }

        return _emptyGlyph;
    }

    public void SynchronizeInhabitants() => LoadInhabitants(_map.Inhabitants);

    public void DrawInhabitants()
    {
        _charactersScreen.Clear();
        Dictionary<Point, Guid> occupants = new Dictionary<Point, Guid>();

        foreach (MapObject<TileInhabitant> inhabitantMapObject in _inhabitants.Values)
        {
            Point screenPosition = WorldToScreenPosition(inhabitantMapObject.Position);
            if (IsOutOfScreen(screenPosition))
                continue;

            if (inhabitantMapObject.Object is Character hidden && !_session.World.IsVisibleToParty(hidden)) continue;
            if (!_map.IsInhabitantKnown(inhabitantMapObject.Object, inhabitantMapObject.Position))
                continue;

            ColoredGlyphBase cell = _charactersScreen.Surface[new Point(screenPosition.X, screenPosition.Y)];
            ColoredGlyph glyph = GetInhabitantGlyph(inhabitantMapObject);
            if (IsTileVisible(inhabitantMapObject.Position))
                glyph = ApplyLighting(glyph, _session.World.Lighting.At(inhabitantMapObject.Position));
            glyph.CopyAppearanceTo(cell);
            occupants[screenPosition] = inhabitantMapObject.Object.Id;
            if (inhabitantMapObject.Object is PlayerCharacter player && _session.IsAway(player))
                CellDecoratorHelpers.SetDecorator(GameIdentities.Instance.PlayerIdentityProvider.GetAwayMarker(), cell);
        }

        RecordOccupantChanges(occupants);
    }

    private void RecordOccupantChanges(Dictionary<Point, Guid> occupants)
    {
        //Nobody stepped in when the map is first drawn.
        if (_occupants is not null)
        {
            foreach (Point cell in _occupants.Keys.Union(occupants.Keys))
            {
                if (_occupants.GetValueOrDefault(cell) != occupants.GetValueOrDefault(cell))
                    _occupantChanges[cell] = _animationTime;
            }
        }

        _occupants = occupants;
    }

    //Players are drawn in the colour of their slot, which is their place in the world's players.
    private ColoredGlyph GetInhabitantGlyph(MapObject<TileInhabitant> inhabitantMapObject)
    {
        TileInhabitantIdentity inhabitantIdentity = GameIdentities.Instance.TileInhabitantIdentityProvider.Get(inhabitantMapObject.Object);
        bool inSight = IsTileVisible(inhabitantMapObject.Position);
        int slot = inhabitantMapObject.Object is PlayerCharacter player ? PlayerIdentityProvider.GetSlot(_session.World, player) : -1;
        if (slot >= 0)
            return GameIdentities.Instance.PlayerIdentityProvider.GetGlyph(inhabitantIdentity, slot, inSight);

        return inSight ? inhabitantIdentity.GetGlyph() : inhabitantIdentity.GetExploredGlyph();
    }

    public void DrawItemContainers()
    {
        _itemContainersScreen.Clear();

        foreach (KeyValuePair<Point, ItemContainer> itemContainer in _itemContainers)
        {
            Point screenPosition = WorldToScreenPosition(itemContainer.Key);
            if (IsOutOfScreen(screenPosition) || !IsTileVisible(itemContainer.Key))
                continue;

            ApplyLighting(_itemContainerGlyph, _session.World.Lighting.At(itemContainer.Key)).CopyAppearanceTo(_itemContainersScreen.Surface[new Point(screenPosition.X, screenPosition.Y)]);
        }
    }

    private void OnMouseMoved(object sender, MouseScreenObjectState state)
    {
        if (state.IsOnScreenObject)
        {
            _hoveredCell = state.CellPosition;

            //Hovering the empty area around a small map is like leaving the map.
            OnTileMouseOver.Invoke(GetMapPositionOrNone(state.CellPosition));
        }
    }
    private void OnMouseButtonClicked(object sender, MouseScreenObjectState state)
    {
        if (state.IsOnScreenObject)
        {
            Point mapPosition = state.CellPosition + _cameraOrigin;
            if (_map.IsOutOfBounds(mapPosition))
                return;

            OnTileClicked.Invoke(mapPosition);
        }
    }
    
    public void OnMouseExit(object sender, MouseScreenObjectState state)
    {
        base.LostMouse(state);
        _hoveredCell = null;
        OnTileMouseOver.Invoke(Point.None);
    }

    public void UpdateView()
    {
        if (_map == _session.World.CurrentMap)
            _session.World.Lighting.Refresh(_map, _session.World.IsDaylight);
        MapObject<TileInhabitant> followed = GetFollowedPlayer();
        _cameraOrigin = new Point(GetCameraOrigin(followed?.Position.X, _cameraOrigin.X, _cameraSize.X, _map.Width, MapBorder.West, MapBorder.East),
                                  GetCameraOrigin(followed?.Position.Y, _cameraOrigin.Y, _cameraSize.Y, _map.Height, MapBorder.North, MapBorder.South));

        //Most updates only move characters: the terrain is drawn again when the camera, the tiles or what is seen changed.
        var terrain = (_map, _cameraOrigin, _cameraSize, _map.TerrainVersion, _map.VisibilityVersion, _session.World.Lighting.Version);
        if (_drawnTerrain != terrain)
        {
            DrawMap();
            _tileMapScreen.IsDirty = true;
            _drawnTerrain = terrain;
        }
        DrawInhabitants();
        DrawItemContainers();
        _charactersScreen.IsDirty = true;
        _itemContainersScreen.IsDirty = true;
    }

    private static ColoredGlyph ApplyLighting(ColoredGlyph glyph, TileLighting lighting)
    {
        if (lighting == TileLighting.Daylight)
            return glyph;
        Color color = glyph.Foreground;
        Color tinted = lighting == TileLighting.Darkness
            ? new Color((byte)(color.R * .55), (byte)(color.G * .65), (byte)(color.B * .85), color.A)
            : new Color(color.R, (byte)(color.G * .95), (byte)(color.B * .85), color.A);
        return new ColoredGlyph(tinted, glyph.Background, glyph.Glyph);
    }

    /// <summary>
    /// The camera follows the hero, or another player on the map while the hero is dead. With nobody to follow it stays where it is.
    /// </summary>
    private MapObject<TileInhabitant> GetFollowedPlayer()
    {
        return _inhabitants.GetValueOrDefault(_hero.Id) ?? _inhabitants.Values.FirstOrDefault(x => x.Object is PlayerCharacter);
    }

    /// <summary>
    /// Camera origin along one axis. When the map is at least as large as the camera, the camera follows the hero
    /// and stays inside the map borders, plus one cell for the arrows of the ones connected with other maps. When the map is smaller than the camera, the map is centered,
    /// so the origin is negative and the cells around the map stay empty.
    /// </summary>
    private int GetCameraOrigin(int? heroCoordinate, int currentOrigin, int cameraSize, int mapSize, MapBorder startBorder, MapBorder endBorder)
    {
        int startMargin = _map.BorderingMaps.ContainsKey(startBorder) ? 1 : 0;
        int endMargin = _map.BorderingMaps.ContainsKey(endBorder) ? 1 : 0;

        if (startMargin + mapSize + endMargin < cameraSize)
            return -((cameraSize - mapSize) / 2);

        int coordinate = heroCoordinate.HasValue ? heroCoordinate.Value - cameraSize / 2 : currentOrigin;
        return Math.Min(Math.Max(coordinate, -startMargin), mapSize + endMargin - cameraSize);
    }
}
