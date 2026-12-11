using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Application.Tests.Screens.Main;

[Collection(SadConsoleCollection.Name)]
public class MapScreenTests
{
    private readonly Citizen _citizen = new Citizen(Guid.NewGuid(), "Bob");

    private RootScreen Create(Point heroPosition)
    {
        return GameScreens.Create(new TestWorldBuilder().WithHeroAt(heroPosition).WithInhabitant(_citizen, new Point(heroPosition.X + 1, heroPosition.Y + 1)).Build());
    }

    private static Point CameraSize(MapScreen map)
    {
        return new Point(map.ContainedScreen.Width / map.CameraZoom, map.ContainedScreen.Height / map.CameraZoom);
    }

    private static IScreenSurface TileSurface(MapScreen map)
    {
        return (IScreenSurface)map.ContainedScreen.Children[0];
    }

    private static IScreenSurface ItemContainerSurface(MapScreen map)
    {
        return (IScreenSurface)map.ContainedScreen.Children[1];
    }

    private static IScreenSurface CharacterSurface(MapScreen map)
    {
        return (IScreenSurface)map.ContainedScreen.Children[2];
    }

    [Fact]
    public void Constructor_StartsAtZoomTwo()
    {
        Assert.Equal(2, Create(new Point(5, 5)).MainScreen.MapScreen.CameraZoom);
    }

    [Fact]
    public void ZoomIn_And_ZoomOut_MoveBetweenOneTwoAndFour()
    {
        MapScreen map = Create(new Point(5, 5)).MainScreen.MapScreen;

        map.ZoomIn();
        Assert.Equal(4, map.CameraZoom);
        map.ZoomIn();
        Assert.Equal(4, map.CameraZoom);
        map.ZoomOut();
        Assert.Equal(2, map.CameraZoom);
        map.ZoomOut();
        Assert.Equal(1, map.CameraZoom);
        map.ZoomOut();
        Assert.Equal(1, map.CameraZoom);
        map.ZoomIn();
        Assert.Equal(2, map.CameraZoom);
    }

    [Fact]
    public void Camera_HeroNearTheTopLeftCorner_IsClampedToTheMapOrigin()
    {
        MapScreen map = Create(new Point(5, 5)).MainScreen.MapScreen;

        Assert.Equal(new Point(5, 5), map.WorldToScreenPosition(new Point(5, 5)));
    }

    [Fact]
    public void Camera_HeroInTheMiddle_IsCenteredOnTheHero()
    {
        MapScreen map = Create(new Point(100, 30)).MainScreen.MapScreen;
        Point cameraSize = CameraSize(map);

        Assert.Equal(new Point(cameraSize.X / 2, cameraSize.Y / 2), map.WorldToScreenPosition(new Point(100, 30)));
    }

    [Fact]
    public void Camera_HeroNearTheBottomRightCorner_IsClampedToTheMapEdge()
    {
        MapScreen map = Create(new Point(197, 57)).MainScreen.MapScreen;
        Point cameraSize = CameraSize(map);

        Assert.Equal(new Point(cameraSize.X - 1, cameraSize.Y - 1), map.WorldToScreenPosition(new Point(199, 59)));
    }

    [Fact]
    public void Camera_FollowsTheHeroWhenItWalks()
    {
        RootScreen root = Create(new Point(100, 30));
        MapScreen map = root.MainScreen.MapScreen;
        Point heroOnScreen = map.WorldToScreenPosition(new Point(100, 30));

        GameScreens.Press(root, SadConsole.Input.Keys.A);

        Assert.Equal(heroOnScreen, map.WorldToScreenPosition(new Point(99, 30)));
    }

    [Fact]
    public void IsOutOfScreen_ChecksTheCameraBounds()
    {
        MapScreen map = Create(new Point(5, 5)).MainScreen.MapScreen;
        Point cameraSize = CameraSize(map);

        Assert.False(map.IsOutOfScreen(new Point(0, 0)));
        Assert.False(map.IsOutOfScreen(cameraSize - new Point(1, 1)));
        Assert.True(map.IsOutOfScreen(new Point(-1, 0)));
        Assert.True(map.IsOutOfScreen(new Point(0, -1)));
        Assert.True(map.IsOutOfScreen(new Point(cameraSize.X, 0)));
        Assert.True(map.IsOutOfScreen(new Point(0, cameraSize.Y)));
    }

    [Fact]
    public void Draw_ShowsTilesAndInhabitantsWithTheirGlyphs()
    {
        RootScreen root = Create(new Point(5, 5));
        MapScreen map = root.MainScreen.MapScreen;
        GameIdentities identities = GameIdentities.Instance;

        Assert.Equal(identities.TileIdentityProvider.Get(Tile.StoneFloor).Symbol, (char)TileSurface(map).Surface[0, 0].Glyph);
        Assert.Equal(identities.TileInhabitantIdentityProvider.Get(root.World.Hero).Symbol, (char)CharacterSurface(map).Surface[5, 5].Glyph);
        Assert.Equal(identities.TileInhabitantIdentityProvider.Get(_citizen).Symbol, (char)CharacterSurface(map).Surface[6, 6].Glyph);
    }

    [Fact]
    public void Draw_ShowsItemContainers()
    {
        RootScreen root = Create(new Point(5, 5));
        MapScreen map = root.MainScreen.MapScreen;
        int emptyGlyph = ItemContainerSurface(map).Surface[3, 3].Glyph;

        map.AddItemContainer(new Point(3, 3), new ItemContainer());
        map.UpdateView();

        Assert.NotEqual(emptyGlyph, ItemContainerSurface(map).Surface[3, 3].Glyph);
    }

    [Fact]
    public void Mirror_MoveAndRemoveInhabitants()
    {
        MapScreen map = Create(new Point(5, 5)).MainScreen.MapScreen;

        map.MoveInhabitant(_citizen, new Point(9, 9));
        Assert.Equal(new Point(9, 9), map.GetInhabitantPosition(_citizen));

        map.RemoveInhabitant(_citizen);
        Assert.Throws<KeyNotFoundException>(() => map.GetInhabitantPosition(_citizen));
    }

    [Fact]
    public void SetMap_ReloadsTheInhabitantsFromTheMap()
    {
        RootScreen root = Create(new Point(5, 5));
        MapScreen map = root.MainScreen.MapScreen;
        map.RemoveInhabitant(_citizen);

        map.SetMap(root.World.CurrentMap);

        Assert.Equal(new Point(6, 6), map.GetInhabitantPosition(_citizen));
    }

    [Fact]
    public void AddItemContainer_TwiceOnTheSameTile_Throws()
    {
        MapScreen map = Create(new Point(5, 5)).MainScreen.MapScreen;
        map.AddItemContainer(new Point(3, 3), new ItemContainer());

        Assert.Throws<Exception>(() => map.AddItemContainer(new Point(3, 3), new ItemContainer()));
        map.RemoveItemContainer(new Point(3, 3));
        map.AddItemContainer(new Point(3, 3), new ItemContainer());
    }

    [Fact]
    public void ClickingATile_ReachesTheMainScreenStateWithWorldCoordinates()
    {
        RootScreen root = Create(new Point(100, 30));
        MapScreen map = root.MainScreen.MapScreen;
        root.MainScreen.SetState(new TileTargetAbilityState(root.MainScreen, root.World, root, new ConsoleRoguelike.Demo.Skills.Abilities.RedMagic.SparkAbility()));
        Point screenPosition = map.WorldToScreenPosition(new Point(101, 31));

        MouseInput.Click(TileSurface(map), screenPosition);

        Assert.Equal(new Point(101, 31), Assert.IsType<CastTileTargetAbilityAction>(root.World.Hero.GetAction(root.World)).TargetTile);
    }

    [Fact]
    public void HoveringAndLeavingTheMap_ReachTheMainScreenState()
    {
        RootScreen root = Create(new Point(5, 5));
        MapScreen map = root.MainScreen.MapScreen;
        root.MainScreen.SetState(new LookAtState(root.MainScreen, root.World, root));

        MouseInput.MoveTo(TileSurface(map), map.WorldToScreenPosition(new Point(6, 6)));
        Assert.Contains(ScreenText.Lines(root.MainScreen.InhabitantInfoScreen), x => x.EndsWith("Bob"));

        MouseInput.MoveAway(TileSurface(map));
        Assert.Contains("No target selected", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
    }

    private const int SmallMapWidth = 20;
    private const int SmallMapHeight = 12;

    private RootScreen CreateSmallMap(int width = SmallMapWidth, int height = SmallMapHeight, Point? heroPosition = null)
    {
        Point hero = heroPosition ?? new Point(5, 5);
        return GameScreens.Create(new TestWorldBuilder().WithSize(width, height).WithHeroAt(hero).WithInhabitant(_citizen, new Point(hero.X + 1, hero.Y + 1)).Build());
    }

    private static int CenteredOffset(int cameraSize, int mapSize)
    {
        return (cameraSize - mapSize) / 2;
    }

    [Fact]
    public void MapSmallerThanTheCamera_CanBeShown()
    {
        World world = new TestWorldBuilder().WithSize(SmallMapWidth, SmallMapHeight).Build();

        RootScreen root = new RootScreen(world, new NullLogger());

        Assert.Equal(2, root.MainScreen.MapScreen.CameraZoom);
    }

    [Fact]
    public void SmallMap_IsCenteredInTheViewport()
    {
        RootScreen root = CreateSmallMap();
        MapScreen map = root.MainScreen.MapScreen;
        Point camera = CameraSize(map);

        Point topLeftOnScreen = map.WorldToScreenPosition(new Point(0, 0));

        Assert.Equal(new Point(CenteredOffset(camera.X, SmallMapWidth), CenteredOffset(camera.Y, SmallMapHeight)), topLeftOnScreen);
        Assert.True(topLeftOnScreen.X > 0 && topLeftOnScreen.Y > 0);
    }

    [Fact]
    public void SmallMap_IsCenteredAtEveryZoomLevel()
    {
        RootScreen root = CreateSmallMap();
        MapScreen map = root.MainScreen.MapScreen;

        foreach (Action zoom in new Action[] { map.ZoomOut, map.ZoomIn, map.ZoomIn })
        {
            zoom();
            Point camera = CameraSize(map);
            Point topLeftOnScreen = map.WorldToScreenPosition(new Point(0, 0));

            Assert.Equal(camera.X > SmallMapWidth ? CenteredOffset(camera.X, SmallMapWidth) : topLeftOnScreen.X, topLeftOnScreen.X);
            Assert.Equal(camera.Y > SmallMapHeight ? CenteredOffset(camera.Y, SmallMapHeight) : topLeftOnScreen.Y, topLeftOnScreen.Y);
            Assert.False(map.IsOutOfScreen(map.WorldToScreenPosition(root.World.CurrentMap.GetInhabitantPosition(root.World.Hero))));
        }
    }

    [Fact]
    public void SmallMap_DrawsTheMapAndLeavesTheCellsAroundItEmpty()
    {
        RootScreen root = CreateSmallMap();
        MapScreen map = root.MainScreen.MapScreen;
        GameIdentities identities = GameIdentities.Instance;
        Point topLeftOnScreen = map.WorldToScreenPosition(new Point(0, 0));
        Point bottomRightOnScreen = map.WorldToScreenPosition(new Point(SmallMapWidth - 1, SmallMapHeight - 1));
        char floor = identities.TileIdentityProvider.Get(Tile.StoneFloor).Symbol;

        Assert.Equal(floor, (char)TileSurface(map).Surface[topLeftOnScreen].Glyph);
        Assert.Equal(floor, (char)TileSurface(map).Surface[bottomRightOnScreen].Glyph);
        Assert.Equal(0, TileSurface(map).Surface[topLeftOnScreen.X - 1, topLeftOnScreen.Y].Glyph);
        Assert.Equal(0, TileSurface(map).Surface[topLeftOnScreen.X, topLeftOnScreen.Y - 1].Glyph);
        Assert.Equal(0, TileSurface(map).Surface[bottomRightOnScreen.X + 1, bottomRightOnScreen.Y].Glyph);
        Assert.Equal(0, TileSurface(map).Surface[0, 0].Glyph);
    }

    [Fact]
    public void SmallMap_DrawsInhabitantsAtTheirCenteredPosition()
    {
        RootScreen root = CreateSmallMap();
        MapScreen map = root.MainScreen.MapScreen;
        GameIdentities identities = GameIdentities.Instance;

        Point heroOnScreen = map.WorldToScreenPosition(new Point(5, 5));
        Point citizenOnScreen = map.WorldToScreenPosition(new Point(6, 6));

        Assert.Equal(identities.TileInhabitantIdentityProvider.Get(root.World.Hero).Symbol, (char)CharacterSurface(map).Surface[heroOnScreen].Glyph);
        Assert.Equal(identities.TileInhabitantIdentityProvider.Get(_citizen).Symbol, (char)CharacterSurface(map).Surface[citizenOnScreen].Glyph);
    }

    [Fact]
    public void SmallMap_StaysCenteredWhenTheHeroWalks()
    {
        RootScreen root = CreateSmallMap();
        MapScreen map = root.MainScreen.MapScreen;
        Point topLeftBefore = map.WorldToScreenPosition(new Point(0, 0));

        GameScreens.Press(root, SadConsole.Input.Keys.D);

        Assert.Equal(new Point(6, 5), root.World.CurrentMap.GetInhabitantPosition(root.World.Hero));
        Assert.Equal(topLeftBefore, map.WorldToScreenPosition(new Point(0, 0)));
    }

    [Fact]
    public void MapSmallerOnlyInWidth_IsCenteredHorizontallyAndFollowsTheHeroVertically()
    {
        RootScreen root = CreateSmallMap(SmallMapWidth, 200, new Point(5, 100));
        MapScreen map = root.MainScreen.MapScreen;
        Point camera = CameraSize(map);

        Point heroOnScreen = map.WorldToScreenPosition(new Point(5, 100));

        Assert.Equal(CenteredOffset(camera.X, SmallMapWidth), map.WorldToScreenPosition(new Point(0, 0)).X);
        Assert.Equal(camera.Y / 2, heroOnScreen.Y);
    }

    [Fact]
    public void SmallMap_ClickingAMapCell_ReachesTheStateWithWorldCoordinates()
    {
        RootScreen root = CreateSmallMap();
        MapScreen map = root.MainScreen.MapScreen;
        root.MainScreen.SetState(new TileTargetAbilityState(root.MainScreen, root.World, root, new ConsoleRoguelike.Demo.Skills.Abilities.RedMagic.SparkAbility()));

        MouseInput.Click(TileSurface(map), map.WorldToScreenPosition(new Point(7, 6)));

        Assert.Equal(new Point(7, 6), Assert.IsType<CastTileTargetAbilityAction>(root.World.Hero.GetAction(root.World)).TargetTile);
    }

    [Fact]
    public void SmallMap_ClickingTheEmptyAreaAroundIt_DoesNothing()
    {
        RootScreen root = CreateSmallMap();
        MapScreen map = root.MainScreen.MapScreen;
        root.MainScreen.SetState(new TileTargetAbilityState(root.MainScreen, root.World, root, new ConsoleRoguelike.Demo.Skills.Abilities.RedMagic.SparkAbility()));

        MouseInput.Click(TileSurface(map), new Point(0, 0));

        Assert.Null(root.World.Hero.GetAction(root.World));
        Assert.IsType<TileTargetAbilityState>(root.MainScreen.State);
    }

    [Fact]
    public void SmallMap_HoveringTheEmptyAreaAroundIt_IsLikeLeavingTheMap()
    {
        RootScreen root = CreateSmallMap();
        MapScreen map = root.MainScreen.MapScreen;
        root.MainScreen.SetState(new LookAtState(root.MainScreen, root.World, root));
        MouseInput.MoveTo(TileSurface(map), map.WorldToScreenPosition(new Point(6, 6)));
        Assert.Contains(ScreenText.Lines(root.MainScreen.InhabitantInfoScreen), x => x.EndsWith("Bob"));

        MouseInput.MoveTo(TileSurface(map), new Point(0, 0));

        Assert.Contains("No target selected", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
    }

    [Fact]
    public void Draw_SkipsItemContainersOutOfTheScreen()
    {
        RootScreen root = Create(new Point(5, 5));
        MapScreen map = root.MainScreen.MapScreen;
        map.AddItemContainer(new Point(190, 55), new ItemContainer());

        map.UpdateView();

        Assert.True(map.IsOutOfScreen(map.WorldToScreenPosition(new Point(190, 55))));
    }
}
