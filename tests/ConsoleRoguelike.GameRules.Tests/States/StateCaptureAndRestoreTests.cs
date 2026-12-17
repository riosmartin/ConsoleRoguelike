using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.GameRules.Tests.States;

/// <summary>
/// Capturing maps and entities by following their references (<see cref="StateCapture"/>), and creating them again
/// (<see cref="StateRestore"/>), with <see cref="StateWriter"/>, <see cref="StateReader"/> and <see cref="StateTypes"/>.
/// The real content and the whole world are round-tripped in Demo.Tests.
/// </summary>
public class StateCaptureAndRestoreTests
{
    private static StateRestore Restore(StateCapture capture)
    {
        return new StateRestore(capture.Maps, capture.Entities);
    }

    [Fact]
    public void StateWriter_AValueWrittenTwice_Throws()
    {
        StateWriter writer = new StateWriter();
        writer.Write("value", 1);

        Assert.Throws<ArgumentException>(() => writer.Write("value", 2));
    }

    [Fact]
    public void StateReader_ReadsIgnoringCaseAndThrowsForMissingValues()
    {
        StateWriter writer = new StateWriter();
        writer.Write("someValue", 4L);
        StateReader reader = new StateReader(Guid.NewGuid(), writer.Values, new StateRestore(new List<MapState>(), new List<EntityState>()));

        Assert.True(reader.Has("SOMEVALUE"));
        Assert.Equal(4, reader.Read<int>("somevalue"));
        Assert.Throws<KeyNotFoundException>(() => reader.Read<int>("other"));
    }

    [Fact]
    public void StateTypes_ResolveTheNamesTheyGive()
    {
        Assert.Equal(typeof(TestStatue), StateTypes.Resolve(StateTypes.GetName(typeof(TestStatue))));
        Assert.Throws<TypeLoadException>(() => StateTypes.Resolve("Nowhere.Missing"));
    }

    [Fact]
    public void Capture_FollowsReferencesAndCapturesEachEntityOnce()
    {
        TestStatue first = new TestStatue(Guid.NewGuid(), "First");
        TestStatue second = new TestStatue(Guid.NewGuid(), "Second", first);
        first.Partner = second;
        StateCapture capture = new StateCapture();

        capture.AddEntity(second);
        capture.AddEntity(first);

        Assert.Equal(new[] { second.Id, first.Id }, capture.Entities.Select(x => x.Id));
        Assert.Equal(typeof(TestStatue).FullName, capture.Entities[0].Type);
        Assert.Equal(new EntityReference(first.Id), capture.Entities[0].Values["partner"]);
    }

    [Fact]
    public void Capture_KeepsTheValuesItHad_WhenTheEntityChangesAndIsCapturedAgain()
    {
        TestStatue statue = new TestStatue(Guid.NewGuid(), "Statue") { Counter = 1 };
        StateCapture before = new StateCapture();
        before.AddEntity(statue);

        statue.Counter = 2;
        StateCapture after = new StateCapture();
        after.AddEntity(statue);

        Assert.Equal(1, before.Entities.Single().Values["counter"]);
        Assert.Equal(2, after.Entities.Single().Values["counter"]);
    }

    [Fact]
    public void Capture_AnEntityThatIsNotRestorable_Throws()
    {
        Assert.Throws<NotSupportedException>(() => new StateCapture().AddEntity(new StaticInhabitant()));
    }

    [Fact]
    public void Restore_CreatesTheEntitiesTheConstructorNeedsFirstAndThenRestoresTheirState()
    {
        TestStatue partner = new TestStatue(Guid.NewGuid(), "Partner") { Counter = 3 };
        TestStatue statue = new TestStatue(Guid.NewGuid(), "Statue", partner) { Counter = 5 };
        StateCapture capture = new StateCapture();
        capture.AddEntity(statue);

        StateRestore restore = Restore(capture);
        TestStatue restored = restore.GetEntity<TestStatue>(statue.Id);

        Assert.Equal("Statue", restored.Label);
        Assert.Equal(5, restored.Counter);
        Assert.Same(restore.GetEntity<TestStatue>(partner.Id), restored.Partner);
        Assert.Equal(3, restored.Partner.Counter);
    }

    [Fact]
    public void Restore_EntitiesThatNeedEachOtherToBeCreated_Throws()
    {
        TestStatue first = new TestStatue(Guid.NewGuid(), "First");
        TestStatue second = new TestStatue(Guid.NewGuid(), "Second", first);
        first.Partner = second;
        StateCapture capture = new StateCapture();
        capture.AddEntity(first);

        Assert.Throws<InvalidOperationException>(() => Restore(capture));
    }

    [Fact]
    public void Restore_AReferenceToAnEntityThatWasNotCaptured_Throws()
    {
        StateWriter writer = new StateWriter();
        writer.Write("label", "Lonely");
        writer.Write("partner", new EntityReference(Guid.NewGuid()));
        writer.Write("counter", 0);
        EntityState state = new EntityState(typeof(TestStatue).FullName, Guid.NewGuid(), new Dictionary<string, object>(writer.Values));

        Assert.Throws<KeyNotFoundException>(() => new StateRestore(new List<MapState>(), new List<EntityState> { state }));
    }

    [Fact]
    public void Restore_ATypeThatIsNotRestorable_Throws()
    {
        EntityState state = new EntityState(typeof(StaticInhabitant).FullName, Guid.NewGuid(), new Dictionary<string, object>());

        Assert.Throws<NotSupportedException>(() => new StateRestore(new List<MapState>(), new List<EntityState> { state }));
    }

    [Fact]
    public void Maps_AreCapturedWithEverythingOnThemAndTheMapsConnectedToThem()
    {
        TileMap first = new TileMap(new Tile[4, 3]);
        TileMap second = new TileMap(new Tile[4, 3]);
        TileMap third = new TileMap(new Tile[4, 3]);
        first.SetTile(1, 1, Tile.StoneWall);
        first.AddTransition(new Point(3, 2), new MapTransition(second, new Point(0, 0)));
        first.ConnectBorder(MapBorder.North, third);
        TestStatue statue = new TestStatue(Guid.NewGuid(), "Statue");
        first.AddInhabitant(statue, new Point(2, 2));
        Item item = TestItems.Create();
        first.AddItem(item, new Point(0, 2), new EventBag());
        first.SetVisibleTiles(new HashSet<Point> { new Point(0, 0) });
        first.SetVisibleTiles(new HashSet<Point> { new Point(1, 0) });
        StateCapture capture = new StateCapture();

        capture.AddMaps(first);
        StateRestore restore = Restore(capture);
        TileMap restored = restore.GetMap(first.Id);

        Assert.Equal(new[] { first.Id, second.Id, third.Id }, capture.Maps.Select(x => x.Id));
        Assert.Equal(Tile.StoneWall, restored.Tiles[1, 1]);
        Assert.Equal(4, restored.Width);
        Assert.Same(restore.GetEntity<TestStatue>(statue.Id), restored.GetInhabitantAt(new Point(2, 2)));
        Assert.Same(restore.GetEntity<Item>(item.Id), Assert.Single(restored.GetItemContainerAt(new Point(0, 2)).Items));
        Assert.Same(restore.GetMap(second.Id), restored.GetTransitionAt(new Point(3, 2)).DestinationMap);
        Assert.Same(restore.GetMap(third.Id), restored.BorderingMaps[MapBorder.North]);
        Assert.Same(restored, restore.GetMap(third.Id).BorderingMaps[MapBorder.South]);
        Assert.Equal(TileVisibility.Explored, restored.GetVisibility(new Point(0, 0)));
        Assert.Equal(TileVisibility.Visible, restored.GetVisibility(new Point(1, 0)));
        Assert.Equal(new[] { new Point(1, 0) }, restored.VisibleTiles);
        Assert.Throws<KeyNotFoundException>(() => restore.GetMap(Guid.NewGuid()));
    }
}
