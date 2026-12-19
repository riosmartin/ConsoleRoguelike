using ConsoleRoguelike.Multiplayer.Sync;

namespace ConsoleRoguelike.Multiplayer.Tests.Sync;

/// <summary>
/// Comparing captured values and the changes between two captures of an entity (<see cref="CapturedValues"/>).
/// </summary>
public class CapturedValuesTests
{
    private static Dictionary<string, object> Values(params (string Key, object Value)[] entries)
    {
        return entries.ToDictionary(x => x.Key, x => x.Value);
    }

    [Fact]
    public void AreEqual_ComparesNestedValuesByContent()
    {
        Guid id = Guid.NewGuid();

        Assert.True(CapturedValues.AreEqual(Values(("a", new List<object> { 1, new EntityReference(id) })), Values(("a", new List<object> { 1, new EntityReference(id) }))));
        Assert.True(CapturedValues.AreEqual(new ValueState("T", Values(("x", 1))), new ValueState("T", Values(("x", 1)))));
        Assert.False(CapturedValues.AreEqual(new ValueState("T", Values(("x", 1))), new ValueState("U", Values(("x", 1)))));
        Assert.False(CapturedValues.AreEqual(new List<object> { 1, 2 }, new List<object> { 2, 1 }));
        Assert.False(CapturedValues.AreEqual(Values(("a", 1)), Values(("a", 1), ("b", 2))));
        Assert.True(CapturedValues.AreEqual(new byte[] { 1, 2 }, new byte[] { 1, 2 }));
        Assert.True(CapturedValues.AreEqual(null, null));
        Assert.False(CapturedValues.AreEqual(null, 1));
    }

    [Fact]
    public void AreEqual_IgnoresTheOrderOfKeysAndTheKindOfCollection()
    {
        Assert.True(CapturedValues.AreEqual(Values(("a", 1), ("b", 2)), Values(("b", 2), ("a", 1))));
        Assert.False(CapturedValues.AreEqual(Values(("a", null)), Values(("b", null))));
        Assert.False(CapturedValues.AreEqual(new List<object> { 1 }, new List<object> { 1, 2 }));
        Assert.True(CapturedValues.AreEqual(new List<object> { 1, 2 }, new[] { 1, 2 }));
        Assert.True(CapturedValues.AreEqual(Values(("a", 1)), new Dictionary<string, int> { { "a", 1 } }));
    }

    [Fact]
    public void Diff_OnlyHasWhatChangedByPathIntoNestedDictionaries()
    {
        Dictionary<string, object> before = Values(("gold", 10), ("resources", Values(("Hp", 100), ("Food", 50))), ("factions", new List<object> { "Player" }));
        Dictionary<string, object> after = Values(("gold", 10), ("resources", Values(("Hp", 100), ("Food", 30))), ("factions", new List<object> { "Player", "Hunter" }));

        Dictionary<string, object> changes = CapturedValues.Diff(before, after);

        Assert.Equal(new[] { "resources.Food", "factions" }, changes.Keys);
        Assert.Equal(30, changes["resources.Food"]);
    }

    [Fact]
    public void Diff_NestedDictionaryWithOtherKeys_IsReplacedWhole()
    {
        Dictionary<string, object> before = Values(("slots", Values(("Head", 1))));
        Dictionary<string, object> after = Values(("slots", Values(("Feet", 1))));

        Assert.Same(after["slots"], CapturedValues.Diff(before, after)["slots"]);
    }

    [Fact]
    public void Apply_SetsEachChangeAtItsPath()
    {
        Dictionary<string, object> values = Values(("gold", 10), ("resources", Values(("Hp", 100), ("Food", 50))));
        Dictionary<string, object> after = Values(("gold", 15), ("resources", Values(("Hp", 100), ("Food", 30))));

        CapturedValues.Apply(values, CapturedValues.Diff(values, after));

        Assert.True(CapturedValues.AreEqual(after, values));
    }

    [Fact]
    public void Apply_AChangeThroughSomethingThatIsNotADictionary_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => CapturedValues.Apply(Values(("gold", 10)), Values(("gold.amount", 3))));
    }

    [Fact]
    public void StateHash_DoesNotDependOnTheOrderInhabitantsWereAdded()
    {
        StateJsonSerializer serializer = new StateJsonSerializer(DemoContent.TypeNames);
        World first = TestGames.CreateWorld(new List<string> { "Ana" });
        StateCapture capture = SyncScope.Capture(first, null, null);
        string hash = StateHash.Compute(capture, first.CaptureProgress(), serializer);
        MapState map = capture.Maps.Single();
        MapState reversed = map with { Inhabitants = map.Inhabitants.AsEnumerable().Reverse().ToList() };
        StateCapture other = new StateCapture();
        typeof(StateCapture).GetField("_maps", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(other, new List<MapState> { reversed });
        foreach (EntityState entity in capture.Entities.Reverse())
        {
            ((List<EntityState>)typeof(StateCapture).GetField("_entities", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(other)).Add(entity);
        }

        Assert.Equal(16, hash.Length);
        Assert.Equal(hash, StateHash.Compute(other, first.CaptureProgress(), serializer));
    }

    [Fact]
    public void StateHash_MatchesTheOriginalDigest()
    {
        Hero hero = new Hero(Guid.Parse("00000000-0000-0000-0000-000000000002"), "Ána 🍎", 100);
        Citizen citizen = new Citizen(Guid.Parse("00000000-0000-0000-0000-000000000001"), "Bo");
        TileMap map = new TileMap(Guid.Parse("00000000-0000-0000-0000-000000000003"),
                                 new[,] { { Tile.StoneFloor, Tile.StoneWall }, { Tile.StoneFloor, Tile.StoneFloor } });
        map.AddInhabitant(hero, new Point(1, 1));
        map.AddInhabitant(citizen, new Point(0, 0));
        World world = new World(new List<PlayerCharacter> { hero }, DemoContent.CreateProperties());
        world.SetMap(map);
        world.Initialize();
        StateJsonSerializer serializer = new StateJsonSerializer(DemoContent.TypeNames);

        string hash = StateHash.Compute(SyncScope.Capture(world, null, null), world.CaptureProgress(), serializer);

        //The canonical state includes passive and cooldown state, and the map's world-time metadata and natural population membership.
        Assert.Equal("2943AD9F91BB50EB", hash);
    }
}
