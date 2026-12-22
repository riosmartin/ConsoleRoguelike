using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Players;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.Shared.Logging;
using SadConsole.Input;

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
    public void Camera_WithAnotherPlayerOnTheMap_FollowsTheHero()
    {
        World world = new TestWorldBuilder().WithHeroAt(new Point(100, 30)).WithInhabitant(new Hero(Guid.NewGuid(), "Friend", 100), new Point(20, 10)).Build();
        MapScreen map = GameScreens.Create(world).MainScreen.MapScreen;
        Point cameraSize = CameraSize(map);

        Assert.Equal(new Point(cameraSize.X / 2, cameraSize.Y / 2), map.WorldToScreenPosition(new Point(100, 30)));
    }

    [Fact]
    public void Camera_WhileTheHeroIsDead_FollowsAnotherPlayer()
    {
        World world = new TestWorldBuilder().WithHeroAt(new Point(100, 30)).WithInhabitant(new Hero(Guid.NewGuid(), "Friend", 100), new Point(60, 20)).Build();
        RootScreen root = GameScreens.Create(world);
        MapScreen map = root.MainScreen.MapScreen;
        Point cameraSize = CameraSize(map);

        map.RemoveInhabitant(root.Session.Hero);
        map.UpdateView();

        Assert.Equal(new Point(cameraSize.X / 2, cameraSize.Y / 2), map.WorldToScreenPosition(new Point(60, 20)));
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

        Assert.Equal(identities.TileIdentityProvider.Get(Tile.StoneFloor).Symbol, (char)TileSurface(map).Surface[3, 3].Glyph);
        Assert.Equal(identities.TileInhabitantIdentityProvider.Get(root.Session.Hero).Symbol, (char)CharacterSurface(map).Surface[5, 5].Glyph);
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

        Assert.Equal(new Point(101, 31), Assert.IsType<CastTileTargetAbilityAction>(root.Session.Hero.GetAction(root.World)).TargetTile);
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

    [Theory]
    [InlineData(Keys.LeftShift, Keys.RightShift)]
    [InlineData(Keys.RightShift, Keys.LeftShift)]
    public void Shift_ShowsTheHoveredCharacter_UntilBothShiftKeysAreReleased(Keys firstShift, Keys secondShift)
    {
        RootScreen root = Create(new Point(5, 5));
        MapScreen map = root.MainScreen.MapScreen;
        Point citizenOnScreen = map.WorldToScreenPosition(new Point(6, 6));
        root.World.CurrentMap.AddItem(DemoItemFactory.Create(typeof(ConsoleRoguelike.Demo.Items.Instances.Food.Apple)), new Point(6, 6), new EventBag());
        MouseInput.MoveTo(TileSurface(map), citizenOnScreen);

        GameScreens.Press(root, firstShift);

        LookAtState state = Assert.IsType<LookAtState>(root.MainScreen.State);
        ScreenSurface cursor = Assert.Single(map.ContainedScreen.Children.OfType<ScreenSurface>(), surface => surface.Width == 1 && surface.Height == 1);
        Assert.Equal(citizenOnScreen, cursor.Position);
        Assert.Contains(ScreenText.Lines(root.MainScreen.InhabitantInfoScreen), x => x.EndsWith("Bob"));
        Assert.Contains("Stone Floor", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
        Assert.Contains("Dropped items: 1", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));

        GameScreens.Press(root, firstShift, secondShift);
        GameScreens.Press(root, secondShift);
        Assert.Same(state, root.MainScreen.State);

        GameScreens.Press(root);

        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.DoesNotContain(cursor, map.ContainedScreen.Children);
        Assert.Contains("Hero Hero", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
        Assert.DoesNotContain("Stone Floor", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
        Assert.DoesNotContain("Dropped items: 1", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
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

        RootScreen root = new RootScreen(new LocalGameSession(world, new NullLogger()));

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
            Assert.False(map.IsOutOfScreen(map.WorldToScreenPosition(root.World.CurrentMap.GetInhabitantPosition(root.Session.Hero))));
        }
    }

    [Fact]
    public void SmallMap_DrawsTheMapAndLeavesTheCellsAroundItEmpty()
    {
        RootScreen root = CreateSmallMap();
        MapScreen map = root.MainScreen.MapScreen;
        root.Session.Hero.AlterStat(CharacterStat.VisionRange, SmallMapWidth, new EventBag());
        root.World.UpdateVisibility();
        map.UpdateView();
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

        Assert.Equal(identities.TileInhabitantIdentityProvider.Get(root.Session.Hero).Symbol, (char)CharacterSurface(map).Surface[heroOnScreen].Glyph);
        Assert.Equal(identities.TileInhabitantIdentityProvider.Get(_citizen).Symbol, (char)CharacterSurface(map).Surface[citizenOnScreen].Glyph);
    }

    [Fact]
    public void SmallMap_StaysCenteredWhenTheHeroWalks()
    {
        RootScreen root = CreateSmallMap();
        MapScreen map = root.MainScreen.MapScreen;
        Point topLeftBefore = map.WorldToScreenPosition(new Point(0, 0));

        GameScreens.Press(root, SadConsole.Input.Keys.D);

        Assert.Equal(new Point(6, 5), root.World.CurrentMap.GetInhabitantPosition(root.Session.Hero));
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

        Assert.Equal(new Point(7, 6), Assert.IsType<CastTileTargetAbilityAction>(root.Session.Hero.GetAction(root.World)).TargetTile);
    }

    [Fact]
    public void SmallMap_ClickingTheEmptyAreaAroundIt_DoesNothing()
    {
        RootScreen root = CreateSmallMap();
        MapScreen map = root.MainScreen.MapScreen;
        root.MainScreen.SetState(new TileTargetAbilityState(root.MainScreen, root.World, root, new ConsoleRoguelike.Demo.Skills.Abilities.RedMagic.SparkAbility()));

        MouseInput.Click(TileSurface(map), new Point(0, 0));

        Assert.Null(root.Session.Hero.GetAction(root.World));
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

    private static void Walk(RootScreen root, SadConsole.Input.Keys key, int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            GameScreens.Press(root, key);
        }
    }

    [Fact]
    public void Fog_TilesNotSeenYet_AreEmpty()
    {
        MapScreen map = Create(new Point(5, 5)).MainScreen.MapScreen;

        Assert.NotEqual(0, TileSurface(map).Surface[11, 5].Glyph);
        Assert.Equal(0, TileSurface(map).Surface[12, 5].Glyph);
    }

    [Fact]
    public void Fog_TilesBehindAWall_AreEmpty()
    {
        RootScreen root = GameScreens.Create(new TestWorldBuilder().WithHeroAt(new Point(5, 5)).WithTile(new Point(7, 5), Tile.StoneWall).Build());
        MapScreen map = root.MainScreen.MapScreen;

        Assert.Equal(GameIdentities.Instance.TileIdentityProvider.Get(Tile.StoneWall).Symbol, (char)TileSurface(map).Surface[7, 5].Glyph);
        Assert.Equal(0, TileSurface(map).Surface[8, 5].Glyph);
    }

    [Fact]
    public void Fog_TilesOutOfSight_KeepTheirGlyphAndColorAtHalfAlphaOverBlack()
    {
        RootScreen root = GameScreens.Create(new TestWorldBuilder().WithHeroAt(new Point(8, 5)).Build());
        MapScreen map = root.MainScreen.MapScreen;
        ColoredGlyphBase cell = TileSurface(map).Surface[2, 5];
        Color color = GameIdentities.Instance.TileIdentityProvider.Get(Tile.StoneFloor).Color;
        int glyph = cell.Glyph;
        Assert.Equal(color, cell.Foreground);

        Walk(root, SadConsole.Input.Keys.D, 1);

        Assert.Equal(glyph, cell.Glyph);
        Assert.Equal(new Color(color.R, color.G, color.B, (byte)128), cell.Foreground);
        Assert.Equal(Color.Black, cell.Background);

        Walk(root, SadConsole.Input.Keys.A, 1);

        Assert.Equal(color, cell.Foreground);
        Assert.Equal(Color.Transparent, cell.Background);
    }

    [Fact]
    public void Fog_CharactersAndItemsOutOfSight_AreNotDrawn()
    {
        RootScreen root = GameScreens.Create(new TestWorldBuilder().WithHeroAt(new Point(8, 5)).WithInhabitant(_citizen, new Point(2, 5)).Build());
        MapScreen map = root.MainScreen.MapScreen;
        map.AddItemContainer(new Point(3, 5), new ItemContainer());
        map.UpdateView();
        int emptyCharacterGlyph = CharacterSurface(map).Surface[0, 0].Glyph;
        int emptyItemGlyph = ItemContainerSurface(map).Surface[0, 0].Glyph;
        Assert.NotEqual(emptyCharacterGlyph, CharacterSurface(map).Surface[2, 5].Glyph);
        Assert.NotEqual(emptyItemGlyph, ItemContainerSurface(map).Surface[3, 5].Glyph);

        Walk(root, SadConsole.Input.Keys.D, 2);

        Assert.Equal(emptyCharacterGlyph, CharacterSurface(map).Surface[2, 5].Glyph);
        Assert.Equal(emptyItemGlyph, ItemContainerSurface(map).Surface[3, 5].Glyph);
    }

    [Fact]
    public void Fog_SignpostsOutOfSight_AreDrawnAtHalfAlphaOnlyOnceSeen()
    {
        Signpost seen = new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);
        Signpost notSeen = new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);
        RootScreen root = GameScreens.Create(new TestWorldBuilder().WithHeroAt(new Point(8, 5)).WithInhabitant(seen, new Point(2, 5)).WithInhabitant(notSeen, new Point(1, 5)).Build());
        MapScreen map = root.MainScreen.MapScreen;
        int emptyGlyph = CharacterSurface(map).Surface[0, 0].Glyph;

        Walk(root, SadConsole.Input.Keys.D, 1);

        Assert.Equal(GameIdentities.Instance.TileInhabitantIdentityProvider.Get(seen).Symbol, (char)CharacterSurface(map).Surface[2, 5].Glyph);
        Assert.Equal(128, CharacterSurface(map).Surface[2, 5].Foreground.A);
        Assert.Equal(emptyGlyph, CharacterSurface(map).Surface[1, 5].Glyph);
    }

    [Fact]
    public void Transition_ShowsTheNewMapWithItsInhabitantsAndItemsOnly()
    {
        RootScreen root = Create(new Point(5, 5));
        MapScreen map = root.MainScreen.MapScreen;
        map.AddItemContainer(new Point(3, 3), new ItemContainer());
        Tile[,] tiles = new Tile[200, 60];
        tiles[12, 10] = Tile.CavernWall;
        TileMap otherMap = new TileMap(tiles);
        Citizen foreigner = new Citizen(Guid.NewGuid(), "Foreigner");
        otherMap.AddInhabitant(foreigner, new Point(10, 12));
        otherMap.AddItem(DemoItemFactory.Create(typeof(ConsoleRoguelike.Demo.Items.Instances.Food.Apple)), new Point(9, 10), new EventBag());
        root.World.CurrentMap.AddTransition(new Point(4, 5), new MapTransition(otherMap, new Point(10, 10)));
        otherMap.AddTransition(new Point(11, 10), new MapTransition(root.World.CurrentMap, new Point(5, 5)));
        int emptyGlyph = ItemContainerSurface(map).Surface[0, 0].Glyph;

        Walk(root, SadConsole.Input.Keys.A, 1);

        Assert.Equal(otherMap.Id, root.World.CurrentMap.Id);
        Assert.Equal(new Point(10, 10), map.GetInhabitantPosition(root.Session.Hero));
        Assert.True(map.InhabitantExists(foreigner));
        Assert.False(map.InhabitantExists(_citizen));
        Assert.Equal(emptyGlyph, ItemContainerSurface(map).Surface[map.WorldToScreenPosition(new Point(3, 3))].Glyph);
        Assert.NotEqual(emptyGlyph, ItemContainerSurface(map).Surface[map.WorldToScreenPosition(new Point(9, 10))].Glyph);
        Assert.Equal(GameIdentities.Instance.TileIdentityProvider.Get(Tile.CavernWall).Symbol, (char)TileSurface(map).Surface[map.WorldToScreenPosition(new Point(12, 10))].Glyph);

        Walk(root, SadConsole.Input.Keys.D, 1);

        Assert.Equal(new Point(5, 5), map.GetInhabitantPosition(root.Session.Hero));
        Assert.True(map.InhabitantExists(_citizen));
        Assert.False(map.InhabitantExists(foreigner));
        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    private static void LeaveWithOneHp(Character character)
    {
        character.AlterResourceCurrentValue(CharacterResource.Hp, 1 - character.GetResourceCurrentValue(CharacterResource.Hp), new EventBag());
    }

    [Fact]
    public void Transition_CharactersActingOnTheNewMapRightAfterArriving_ArePresentedOnIt()
    {
        RootScreen root = Create(new Point(5, 5));
        TileMap otherMap = new TileMap(new Tile[200, 60]);
        Citizen victim = new Citizen(Guid.NewGuid(), "Victim");
        victim.AddItem(DemoItemFactory.Create(typeof(ConsoleRoguelike.Demo.Items.Instances.Food.Apple)));
        LeaveWithOneHp(victim);
        otherMap.AddInhabitant(victim, new Point(10, 16));
        otherMap.AddInhabitant(new Bandit(Guid.NewGuid(), "Killer"), new Point(10, 17));
        root.World.CurrentMap.AddTransition(new Point(4, 5), new MapTransition(otherMap, new Point(10, 10)));

        //The bandit kills it on the same frames in which the hero arrives, dropping its items on a map that was just loaded.
        Walk(root, SadConsole.Input.Keys.A, 1);
        GameLoop.Settle(root);

        Assert.Contains("Victim died!", GameScreens.LogText(root));
        Assert.False(root.MainScreen.MapScreen.InhabitantExists(victim));
        Assert.NotEqual(0, ItemContainerSurface(root.MainScreen.MapScreen).Surface[root.MainScreen.MapScreen.WorldToScreenPosition(new Point(10, 16))].Glyph);
    }

    [Fact]
    public void Teleport_MovesTheHeroAndTheCameraWhileTheRestOfTheMapKeepsActing()
    {
        Citizen victim = new Citizen(Guid.NewGuid(), "Victim");
        victim.AddItem(DemoItemFactory.Create(typeof(ConsoleRoguelike.Demo.Items.Instances.Food.Apple)));
        RootScreen root = GameScreens.Create(new TestWorldBuilder().WithHeroAt(new Point(5, 5)).WithInhabitant(victim, new Point(106, 30))
                                                                  .WithInhabitant(new Bandit(Guid.NewGuid(), "Killer"), new Point(107, 30))
                                                                  .Build());
        MapScreen map = root.MainScreen.MapScreen;
        root.World.CurrentMap.AddTransition(new Point(4, 5), new MapTransition(root.World.CurrentMap, new Point(100, 30)));
        LeaveWithOneHp(victim);

        //The bandit kills the citizen in the same engine step as the teleport, dropping its items.
        Walk(root, SadConsole.Input.Keys.A, 1);

        Point cameraSize = CameraSize(map);
        Assert.Equal(new Point(100, 30), map.GetInhabitantPosition(root.Session.Hero));
        Assert.Equal(new Point(cameraSize.X / 2, cameraSize.Y / 2), map.WorldToScreenPosition(new Point(100, 30)));
        Assert.False(map.InhabitantExists(victim));
        Assert.Contains("Victim died!", GameScreens.LogText(root));
    }

    private static int GlyphAt(MapScreen map, Point mapPosition)
    {
        return TileSurface(map).Surface[map.WorldToScreenPosition(mapPosition)].Glyph;
    }

    private static int Arrow(MapBorder border)
    {
        return GameIdentities.Instance.MapBorderIdentityProvider.Get(border).Symbol;
    }

    private RootScreen CreateWithBorders(Point heroPosition, params MapBorder[] borders)
    {
        World world = new TestWorldBuilder().WithHeroAt(heroPosition).Build();
        foreach (MapBorder border in borders)
        {
            world.CurrentMap.ConnectBorder(border, new TileMap(new Tile[200, 60]));
        }
        return GameScreens.Create(world);
    }

    [Fact]
    public void ConnectedBorders_ShowArrowsOutsideTheMapNextToTheTilesInSight()
    {
        MapScreen map = CreateWithBorders(new Point(2, 2), MapBorder.North, MapBorder.West).MainScreen.MapScreen;

        Assert.Equal(new Point(1, 1), map.WorldToScreenPosition(new Point(0, 0)));
        Assert.Equal(Arrow(MapBorder.West), GlyphAt(map, new Point(-1, 2)));
        Assert.Equal(Arrow(MapBorder.North), GlyphAt(map, new Point(2, -1)));
        Assert.Equal(0, GlyphAt(map, new Point(-1, 0)));
        Assert.Equal(0, GlyphAt(map, new Point(0, -1)));
        Assert.Equal(0, GlyphAt(map, new Point(-1, -1)));
        Assert.Equal(0, GlyphAt(map, new Point(-1, 12)));
    }

    [Fact]
    public void ConnectedBorders_AtTheEndOfTheMap_ShowTheirArrowsToo()
    {
        MapScreen map = CreateWithBorders(new Point(197, 57), MapBorder.South, MapBorder.East).MainScreen.MapScreen;

        Assert.Equal(Arrow(MapBorder.East), GlyphAt(map, new Point(200, 57)));
        Assert.Equal(Arrow(MapBorder.South), GlyphAt(map, new Point(197, 60)));
    }

    [Fact]
    public void BordersWithoutAMap_DontShowArrowsNorMoveTheCamera()
    {
        MapScreen map = CreateWithBorders(new Point(2, 2), MapBorder.South).MainScreen.MapScreen;

        Assert.Equal(new Point(0, 0), map.WorldToScreenPosition(new Point(0, 0)));
    }

    [Fact]
    public void Arrows_OfExploredTiles_AreDimmed()
    {
        RootScreen root = CreateWithBorders(new Point(6, 5), MapBorder.West);
        MapScreen map = root.MainScreen.MapScreen;

        Walk(root, SadConsole.Input.Keys.D, 1);

        ColoredGlyphBase cell = TileSurface(map).Surface[map.WorldToScreenPosition(new Point(-1, 5))];
        Assert.Equal(Arrow(MapBorder.West), cell.Glyph);
        Assert.Equal(128, cell.Foreground.A);
    }

    [Fact]
    public void WalkingTowardsAnArrow_ShowsTheBorderingMap()
    {
        RootScreen root = CreateWithBorders(new Point(0, 5), MapBorder.West);
        MapScreen map = root.MainScreen.MapScreen;
        TileMap firstMap = root.World.CurrentMap;

        Walk(root, SadConsole.Input.Keys.A, 1);

        Assert.Equal(firstMap.BorderingMaps[MapBorder.West].Id, root.World.CurrentMap.Id);
        Assert.Equal(new Point(199, 5), map.GetInhabitantPosition(root.Session.Hero));
        Assert.Equal(Arrow(MapBorder.East), GlyphAt(map, new Point(200, 5)));

        Walk(root, SadConsole.Input.Keys.D, 1);

        Assert.Equal(firstMap.Id, root.World.CurrentMap.Id);
        Assert.Equal(new Point(0, 5), map.GetInhabitantPosition(root.Session.Hero));
    }

    [Fact]
    public void Players_AreDrawnInTheColourOfTheirSlot()
    {
        Hero bo = new Hero(Guid.NewGuid(), "Bo", 100);
        RootScreen root = GameScreens.Create(new TestGameSession(new TestWorldBuilder().WithPlayer(bo, new Point(6, 5)).Build()));
        MapScreen map = root.MainScreen.MapScreen;
        PlayerIdentityProvider players = GameIdentities.Instance.PlayerIdentityProvider;
        ColoredGlyphBase heroCell = CharacterSurface(map).Surface[map.WorldToScreenPosition(new Point(5, 5))];
        ColoredGlyphBase boCell = CharacterSurface(map).Surface[map.WorldToScreenPosition(new Point(6, 5))];

        Assert.Equal(players.GetColor(0), heroCell.Foreground);
        Assert.Equal(players.GetColor(1), boCell.Foreground);
        Assert.Equal(GameIdentities.Instance.TileInhabitantIdentityProvider.Get(bo).Symbol, (char)boCell.Glyph);
        Assert.NotEqual(heroCell.Foreground, boCell.Foreground);
    }

    [Fact]
    public void AwayPlayers_HaveTheAwayMarker_UntilTheyComeBack()
    {
        Hero bo = new Hero(Guid.NewGuid(), "Bo", 100);
        TestGameSession session = new TestGameSession(new TestWorldBuilder().WithPlayer(bo, new Point(6, 5)).Build());
        RootScreen root = GameScreens.Create(session);
        MapScreen map = root.MainScreen.MapScreen;
        CellDecorator expected = GameIdentities.Instance.PlayerIdentityProvider.GetAwayMarker();

        session.AwayPlayers.Add(bo);
        map.UpdateView();
        ColoredGlyphBase boCell = CharacterSurface(map).Surface[map.WorldToScreenPosition(new Point(6, 5))];
        CellDecorator marker = Assert.Single(boCell.Decorators);
        Assert.Equal(297, marker.Glyph);
        Assert.Equal(expected.Color, marker.Color);
        Assert.True(CharacterSurface(map).Surface[map.WorldToScreenPosition(new Point(5, 5))].Decorators is not { Count: > 0 });

        session.AwayPlayers.Remove(bo);
        map.UpdateView();
        Assert.True(CharacterSurface(map).Surface[map.WorldToScreenPosition(new Point(6, 5))].Decorators is not { Count: > 0 });
    }

    //A screen of its own, which the game loop hasn't advanced yet.
    private static MapScreen CreateUnanimated(World world)
    {
        MainScreen main = GameScreens.Create(world).MainScreen;
        MapScreen map = new MapScreen(world.CurrentMap, main.RootScreen.Session, main.MapScreen.Width, main.MapScreen.Height);
        map.UpdateView();
        return map;
    }

    [Fact]
    public void Update_WaterInSight_ChangesFrameEvery400Milliseconds()
    {
        Point water = new Point(7, 5);
        MapScreen map = CreateUnanimated(new TestWorldBuilder().WithTile(water, Tile.Water).Build());
        Assert.Equal(290, GlyphAt(map, water));

        map.Update(TimeSpan.FromMilliseconds(390));
        Assert.Equal(290, GlyphAt(map, water));

        map.Update(TimeSpan.FromMilliseconds(10));
        Assert.Equal(302, GlyphAt(map, water));

        map.Update(TimeSpan.FromMilliseconds(400));
        Assert.Equal(303, GlyphAt(map, water));

        map.Update(TimeSpan.FromMilliseconds(400));
        Assert.Equal(290, GlyphAt(map, water));
    }

    [Fact]
    public void Update_WaterInSight_KeepsItsFrameWhenTheMapIsDrawnAgain()
    {
        Point water = new Point(7, 5);
        MapScreen map = CreateUnanimated(new TestWorldBuilder().WithTile(water, Tile.Water).Build());
        map.Update(TimeSpan.FromMilliseconds(400));

        map.UpdateView();

        Assert.Equal(302, GlyphAt(map, water));
    }

    [Fact]
    public void Update_VisibleHearth_FlickersAndExploredHearthStaysStill()
    {
        Point hearth = new Point(7, 5);
        World world = new TestWorldBuilder().WithTile(hearth, Tile.Hearth).Build();
        MapScreen map = CreateUnanimated(world);
        Color ColorAtHearth() => TileSurface(map).Surface[map.WorldToScreenPosition(hearth)].Foreground;
        Color initialColor = ColorAtHearth();
        Assert.Equal(275, GlyphAt(map, hearth));

        map.Update(TimeSpan.FromMilliseconds(400));
        Assert.NotEqual(initialColor, ColorAtHearth());
        Assert.Equal(304, GlyphAt(map, hearth));
        Color animatedColor = ColorAtHearth();
        map.UpdateView();
        Assert.Equal(animatedColor, ColorAtHearth());
        Assert.Equal(304, GlyphAt(map, hearth));

        map.Update(TimeSpan.FromMilliseconds(400));
        Assert.Equal(305, GlyphAt(map, hearth));
        map.Update(TimeSpan.FromMilliseconds(400));
        Assert.Equal(306, GlyphAt(map, hearth));
        map.Update(TimeSpan.FromMilliseconds(400));
        Assert.Equal(275, GlyphAt(map, hearth));
        Assert.Equal(initialColor, ColorAtHearth());

        world.CurrentMap.SetVisibleTiles(new HashSet<Point> { new Point(5, 5) });
        map.UpdateView();
        Color exploredColor = ColorAtHearth();
        map.Update(TimeSpan.FromMilliseconds(400));
        Assert.Equal(exploredColor, ColorAtHearth());
        Assert.Equal(275, GlyphAt(map, hearth));
    }

    [Fact]
    public void Update_ExploredWater_StaysStill()
    {
        Point water = new Point(7, 5);
        World world = new TestWorldBuilder().WithTile(water, Tile.Water).Build();
        MapScreen map = CreateUnanimated(world);
        world.CurrentMap.SetVisibleTiles(new HashSet<Point> { new Point(5, 5) });
        map.UpdateView();

        map.Update(TimeSpan.FromMilliseconds(400));

        Assert.Equal(290, GlyphAt(map, water));
    }

    [Fact]
    public void Update_AnimatingWater_ChangesNothingElse()
    {
        Point floor = new Point(6, 4);
        MapScreen map = CreateUnanimated(new TestWorldBuilder().WithTile(new Point(7, 5), Tile.Water).Build());
        int glyph = GlyphAt(map, floor);

        map.Update(TimeSpan.FromMilliseconds(400));

        Assert.Equal(glyph, GlyphAt(map, floor));
    }

    [Fact]
    public void UpdateView_NothingButCharactersMoved_DoesNotDrawTheTerrainAgain()
    {
        RootScreen root = Create(new Point(5, 5));
        MapScreen map = root.MainScreen.MapScreen;
        TileSurface(map).IsDirty = false;

        map.MoveInhabitant(_citizen, new Point(7, 7));
        map.UpdateView();

        Assert.False(TileSurface(map).IsDirty);
        Assert.True(CharacterSurface(map).IsDirty);
    }

    [Fact]
    public void UpdateView_ATileChanged_DrawsTheTerrainAgain()
    {
        RootScreen root = Create(new Point(5, 5));
        MapScreen map = root.MainScreen.MapScreen;
        TileSurface(map).IsDirty = false;

        root.World.CurrentMap.SetTile(6, 5, Tile.StoneWall);
        map.UpdateView();

        Assert.True(TileSurface(map).IsDirty);
    }
}
