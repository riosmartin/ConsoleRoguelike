using Xunit.Abstractions;

namespace ConsoleRoguelike.Multiplayer.Tests.Serialization;

/// <summary>
/// Whole worlds (full snapshots, save games) through JSON: <see cref="StateJsonSerializer"/>.
/// </summary>
public class WorldJsonTests
{
    private readonly ITestOutputHelper _output;
    private readonly StateJsonSerializer _serializer = new StateJsonSerializer(DemoContent.TypeNames);

    public WorldJsonTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void GeneratedWorld_ThroughJson_IsRestoredAsItWas()
    {
        World world = new WorldGenerator().Generate(new List<string> { "Ana", "Bo" });
        string json = _serializer.SerializeWorld(world.CaptureState());

        World restored = World.RestoreState(_serializer.DeserializeWorld(json), world.Properties);

        Assert.Equal(json, _serializer.SerializeWorld(restored.CaptureState()));
    }

    [Fact]
    public void GeneratedWorld_Compressed_IsRestoredAsItWas()
    {
        World world = new WorldGenerator().Generate();
        WorldState state = world.CaptureState();

        WorldState restored = _serializer.DeserializeWorldCompressed(_serializer.SerializeWorldCompressed(state));

        Assert.Equal(_serializer.SerializeWorld(state), _serializer.SerializeWorld(restored));
    }

    [Fact]
    public void GeneratedWorldWithEightPlayers_FullSnapshotSize()
    {
        World world = new WorldGenerator().Generate(Enumerable.Range(1, 8).Select(x => $"Player {x}").ToList());
        WorldState state = world.CaptureState();

        int json = System.Text.Encoding.UTF8.GetByteCount(_serializer.SerializeWorld(state));
        int compressed = _serializer.SerializeWorldCompressed(state).Length;

        _output.WriteLine($"{state.Maps.Count} maps, {state.Entities.Count} entities: {json / 1024} KB of JSON, {compressed / 1024} KB compressed");
        Assert.InRange(compressed, 1, 1024 * 1024);
    }

    [Fact]
    public void Json_UsesTheCompactForms()
    {
        MessageTestWorld test = new MessageTestWorld();

        string json = _serializer.SerializeWorld(test.World.CaptureState());

        Assert.Contains($"\"lastAttacker\":null", json);
        //The headstone refers to the dead player.
        Assert.Contains($"\"player\":{{\"$e\":\"{test.DeadFriend.Id}\"}}", json);
        Assert.Contains("{\"$t\":\"ItemCondition\",\"currentValue\":50}", json);
        Assert.Contains("\"factions\":[\"Player\"]", json);
        Assert.Contains("\"Position\":[1,1]", json);
    }

    [Fact]
    public void CanonicalJson_SortsNestedKeysAndKeepsArrayOrder()
    {
        Guid entityId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        Guid mapId = Guid.Parse("00000000-0000-0000-0000-000000000002");
        Dictionary<string, object> value = new Dictionary<string, object>
        {
            { "z", new[] { 2, 1 } },
            { "child", new Dictionary<string, object> { { "b", new MapReference(mapId) }, { "a", new EntityReference(entityId) } } },
            { "A", StateValues.Capture(new ItemCondition(50)) },
        };

        string json = _serializer.SerializeCanonical(value);

        Assert.Equal("{\"A\":{\"$t\":\"ItemCondition\",\"currentValue\":50},\"child\":{\"a\":{\"$e\":\"00000000-0000-0000-0000-000000000001\"},\"b\":{\"$m\":\"00000000-0000-0000-0000-000000000002\"}},\"z\":[2,1]}", json);
    }
}
