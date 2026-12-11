using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Maps.MapObjects;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main;

public class MapScreen : MarginContainer
{
    public delegate void OnTileMouseNotification(Point point);
    public event OnTileMouseNotification OnTileMouseOver;
    public event OnTileMouseNotification OnTileClicked;
    
    private static readonly ColoredGlyph _itemContainerGlyph = new ColoredGlyph(Color.Yellow, Color.Transparent, 248);
    private static readonly ColoredGlyph _outsideMapGlyph = new ColoredGlyph(Color.Transparent, Color.Transparent, 0);
    private TileMap _map;
    private readonly ScreenSurface _tileMapScreen;
    private readonly ScreenSurface _charactersScreen;
    private readonly ScreenSurface _itemContainersScreen;
    private Point _cameraOrigin;
    private Point _cameraSize;
    private Dictionary<Guid, MapObject<TileInhabitant>> _inhabitants;
    private Dictionary<Point,ItemContainer> _itemContainers;

    public int CameraZoom { get; private set; }

    public MapScreen(TileMap map, int screenWidth, int screenHeight) : base("MAP", new ScreenSurface(screenWidth - 2, screenHeight - 2))
    {
        _map = map;
        LoadInhabitants(_map.Inhabitants);  
        LoadItemContainers(_map.ItemContainers);
        _tileMapScreen = new ScreenSurface(ContainedScreen.Width, ContainedScreen.Height);
        _charactersScreen = new ScreenSurface(ContainedScreen.Width, ContainedScreen.Height);
        _itemContainersScreen = new ScreenSurface(ContainedScreen.Width, ContainedScreen.Height);
        SetZoom(2);
        ContainedScreen.Children.Add(_tileMapScreen);
        ContainedScreen.Children.Add(_itemContainersScreen);
        ContainedScreen.Children.Add(_charactersScreen);
        _charactersScreen.UseMouse = false;
        _itemContainersScreen.UseMouse = false;
        _tileMapScreen.UseMouse = true;
        UseMouse = false;
        _tileMapScreen.MouseMove += OnMouseMoved;
        _tileMapScreen.MouseExit += OnMouseExit;
        _tileMapScreen.MouseButtonClicked += OnMouseButtonClicked;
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
        _charactersScreen.Clear();
        _itemContainersScreen.Clear();
        _tileMapScreen.FontSize = FontSize * zoom;
        _charactersScreen.FontSize = FontSize * zoom;
        _itemContainersScreen.FontSize = FontSize * zoom;
        _cameraSize = new Point(ContainedScreen.Width / zoom, ContainedScreen.Height / zoom);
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
        LoadInhabitants(_map.Inhabitants);
    }

    public void RemoveInhabitant(TileInhabitant inhabitant)
    {
        _inhabitants.Remove(inhabitant.Id);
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

    public void DrawMap()
    {
        for (int col = 0; col < _cameraSize.X; col++)
        {
            for (int row = 0; row < _cameraSize.Y; row++)
            {
                Point mapPosition = new Point(col, row) + _cameraOrigin;

                //A map smaller than the camera is centered, so the cells around it are left empty.
                if (_map.IsOutOfBounds(mapPosition))
                {
                    _outsideMapGlyph.CopyAppearanceTo(_tileMapScreen.Surface[new Point(col, row)]);
                    continue;
                }

                TileIdentity tileIdentity = GameIdentities.Instance.TileIdentityProvider.Get(_map.GetTile(mapPosition));
                tileIdentity.GetGlyph().CopyAppearanceTo(_tileMapScreen.Surface[new Point(col, row)]);
            }
        }
    }

    public void DrawInhabitants()
    {
        _charactersScreen.Clear();

        foreach (MapObject<TileInhabitant> inhabitantMapObject in _inhabitants.Values)
        {
            Point screenPosition = WorldToScreenPosition(inhabitantMapObject.Position);
            if (IsOutOfScreen(screenPosition))
                continue;

            TileInhabitantIdentity inhabitantIdentity = GameIdentities.Instance.TileInhabitantIdentityProvider.Get(inhabitantMapObject.Object);
            inhabitantIdentity.GetGlyph().CopyAppearanceTo(_charactersScreen.Surface[new Point(screenPosition.X, screenPosition.Y)]);
        }
    }

    public void DrawItemContainers()
    {
        _itemContainersScreen.Clear();

        foreach (KeyValuePair<Point, ItemContainer> itemContainer in _itemContainers)
        {
            Point screenPosition = WorldToScreenPosition(itemContainer.Key);
            if (IsOutOfScreen(screenPosition))
                continue;

            _itemContainerGlyph.CopyAppearanceTo(_itemContainersScreen.Surface[new Point(screenPosition.X, screenPosition.Y)]);
        }
    }

    private void OnMouseMoved(object sender, MouseScreenObjectState state)
    {
        if (state.IsOnScreenObject)
        {
            Point mapPosition = state.CellPosition + _cameraOrigin;

            //Hovering the empty area around a small map is like leaving the map.
            OnTileMouseOver.Invoke(_map.IsOutOfBounds(mapPosition) ? Point.None : mapPosition);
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
        OnTileMouseOver.Invoke(Point.None);
    }

    public void UpdateView()
    {
        MapObject<TileInhabitant> hero = _inhabitants.Values.SingleOrDefault(x => x.Object is PlayerCharacter);
        _cameraOrigin = new Point(GetCameraOrigin(hero?.Position.X, _cameraOrigin.X, _cameraSize.X, _map.Width),
                                  GetCameraOrigin(hero?.Position.Y, _cameraOrigin.Y, _cameraSize.Y, _map.Height));

        DrawMap();
        DrawInhabitants();
        DrawItemContainers();
        _charactersScreen.IsDirty = true;
        _tileMapScreen.IsDirty = true;
        _itemContainersScreen.IsDirty = true;
    }

    /// <summary>
    /// Camera origin along one axis. When the map is at least as large as the camera, the camera follows the hero
    /// and stays inside the map borders. When the map is smaller than the camera, the map is centered,
    /// so the origin is negative and the cells around the map stay empty.
    /// </summary>
    private static int GetCameraOrigin(int? heroCoordinate, int currentOrigin, int cameraSize, int mapSize)
    {
        if (mapSize < cameraSize)
            return -((cameraSize - mapSize) / 2);

        int coordinate = heroCoordinate.HasValue ? heroCoordinate.Value - cameraSize / 2 : currentOrigin;
        return Math.Min(Math.Max(coordinate, 0), mapSize - cameraSize);
    }
}
