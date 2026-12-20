using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.Demo.Inhabitants.Resources;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Ingots;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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

    [Theory]
    [InlineData("Wood")]
    [InlineData(0)]
    public void LegacyWoodEquipment_LoadsAsBronze(object legacyMaterial)
    {
        World world = TestGames.CreateWorld(new List<string> { "Ana" });
        HandAxe axe = new HandAxe(Guid.NewGuid(), new ItemCondition(81), new ItemQuality(52), Material.Bronze);
        world.Players[0].AddItem(axe);
        WorldState state = world.CaptureState();
        EntityState item = state.Entities.Single(x => x.Id == axe.Id);
        item.Values["material"] = legacyMaterial;
        item.Values["baseValue"] = 100;

        World restored = World.RestoreState(_serializer.DeserializeWorld(_serializer.SerializeWorld(state)), world.Properties);
        HandAxe loaded = Assert.Single(restored.Players[0].GetItems().OfType<HandAxe>());
        Assert.Equal(Material.Bronze, loaded.Material);
        Assert.Equal(axe.Id, loaded.Id);
        Assert.Equal(81, loaded.Condition.CurrentValue);
        Assert.Equal(52, loaded.Quality.CurrentValue);
        Assert.Equal(150, loaded.BaseValue);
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
    public void ActivePassivesAndCooldowns_RoundTripWithoutReapplyingMutations()
    {
        World world = TestGames.CreateWorld(new List<string> { "Ana" });
        PlayerCharacter hero = world.Players[0];
        var affinity = new ConsoleRoguelike.Demo.Skills.Abilities.ArcaneAffinityAbility();
        var blue = new ConsoleRoguelike.Demo.Skills.Abilities.BlueManaCapacityAbility();
        var berry = new ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic.BerrycraftAbility();
        var events = new EventBag();
        hero.AlterBaseSkill(ConsoleRoguelike.GameRules.Characters.Skills.CharacterSkill.RedMagic, 15, events);
        hero.StartAbilityCooldown(berry, world.CurrentRound);
        string json = _serializer.SerializeWorld(world.CaptureState());
        World restored = World.RestoreState(_serializer.DeserializeWorld(json), world.Properties);
        hero = restored.Players[0];

        Assert.Equal(json, _serializer.SerializeWorld(restored.CaptureState()));
        Assert.True(hero.IsPassiveActive(affinity));
        Assert.True(hero.IsPassiveActive(blue));
        Assert.Equal(4, hero.GetResourceMaxValue(CharacterResource.BlueMana));
        Assert.Equal(5, hero.GetAbilityCooldown(berry, restored.CurrentRound));
        hero.AlterBaseSkill(ConsoleRoguelike.GameRules.Characters.Skills.CharacterSkill.RedMagic, -15, events);
        Assert.False(hero.IsPassiveActive(affinity));
        Assert.False(hero.IsPassiveActive(blue));
        Assert.Equal(0, hero.GetResourceMaxValue(CharacterResource.BlueMana));
        restored.AdvanceRounds(5, events);
        Assert.Equal(0, hero.GetAbilityCooldown(berry, restored.CurrentRound));
    }

    [Fact]
    public void GeneratedWorld_Compressed_IsRestoredAsItWas()
    {
        World world = new WorldGenerator().Generate();
        PlayerCharacter hero = world.Players[0];
        GeneralTrader bob = world.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<GeneralTrader>().Single();
        Pickaxe tool = bob.GetItemsForSale().OfType<Pickaxe>().First();
        EventBag events = new EventBag();
        BuyItemsAction buy = new BuyItemsAction(new List<Item> { tool }, bob);
        Assert.IsType<SuccessfulActionResult>(buy.Validate(hero, world));
        buy.Perform(hero, world, events);
        tool.AlterCondition(-1, events);
        hero.AddItem(new WoodLog(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(63)));
        hero.AddItem(new CookedFish(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(47)));
        hero.AddItem(new BronzeIngot(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(54)));
        hero.AddItem(new HandAxe(Guid.NewGuid(), new ItemCondition(81), new ItemQuality(52), Material.Bronze));
        TileMap forest = world.CurrentMap.BorderingMaps.Values.First();
        List<Tree> trees = forest.Inhabitants.Values.Select(x => x.Object).OfType<Tree>().ToList();
        forest.RemoveInhabitant(trees[0]);

        WorldState state = world.CaptureState();

        WorldState restored = _serializer.DeserializeWorldCompressed(_serializer.SerializeWorldCompressed(state));

        Assert.Equal(_serializer.SerializeWorld(state), _serializer.SerializeWorld(restored));
        Assert.DoesNotContain(restored.Entities, x => x.Id == trees[0].Id);
        Assert.Contains(restored.Entities, x => x.Id == trees[1].Id);
        World loaded = World.RestoreState(restored, world.Properties);
        GeneralTrader loadedBob = loaded.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<GeneralTrader>().Single();
        Assert.Equal(bob.Gold, loadedBob.Gold);
        Assert.DoesNotContain(loadedBob.GetItemsForSale(), x => x.Id == tool.Id);
        Assert.Equal(tool.Condition.CurrentValue, loaded.Players[0].GetItems().OfType<Pickaxe>().Single().Condition.CurrentValue);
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

    [Fact]
    public void CanonicalJson_OfARecord_SortsItsPropertiesAndKeepsTheFormats()
    {
        Guid id = Guid.Parse("00000000-0000-0000-0000-000000000003");
        EntityState state = new EntityState("Type", id, new Dictionary<string, object>
        {
            { "position", new Point(-1, 2) },
            { "faction", CharacterFaction.Player },
            { "chance", 0.1f },
            { "bytes", new byte[] { 1, 2, 255 } },
            { "none", null },
        });

        string json = _serializer.SerializeCanonical(state);

        Assert.Equal("{\"Id\":\"00000000-0000-0000-0000-000000000003\",\"Type\":\"Type\",\"Values\":{\"bytes\":\"AQL/\",\"chance\":0.1,\"faction\":\"Player\",\"none\":null,\"position\":[-1,2]}}", json);
    }

    [Fact]
    public void CanonicalJson_OfNullablePoints_IsTheSameAsTheSerializers()
    {
        //The converter only matches points that aren't declared as nullable.
        Assert.Equal("[null,{\"X\":3,\"Y\":4}]", _serializer.SerializeCanonical(new Point?[] { null, new Point(3, 4) }));
        Assert.Equal("{\"A\":1,\"P\":{\"X\":5,\"Y\":6}}", _serializer.SerializeCanonical(new { P = (Point?)new Point(5, 6), A = 1 }));
    }

    [Fact]
    public void CanonicalJson_OfAWorldWithEveryItem_IsTheWorldsJsonWithItsKeysSorted()
    {
        World world = new WorldGenerator().Generate(new List<string> { "Ána \"the cook\"" });
        foreach (Type itemType in DemoContent.ConcreteTypes<Item>())
        {
            world.Players[0].AddItem(DemoContent.CreateItem(itemType));
        }
        WorldState state = world.CaptureState();
        using JsonTextReader reader = new JsonTextReader(new StringReader(_serializer.SerializeWorld(state))) { DateParseHandling = DateParseHandling.None };

        string json = _serializer.SerializeCanonical(state);

        Assert.Equal(SortKeys(JToken.Load(reader)).ToString(Formatting.None), json);
    }

    private static JToken SortKeys(JToken token)
    {
        return token switch
        {
            JObject json => new JObject(json.Properties().OrderBy(x => x.Name, StringComparer.Ordinal).Select(x => new JProperty(x.Name, SortKeys(x.Value)))),
            JArray array => new JArray(array.Select(SortKeys)),
            _ => token,
        };
    }

    [Fact]
    public void CanonicalJson_KeysThatNeedEscaping_AreEscaped()
    {
        Dictionary<string, object> value = new Dictionary<string, object>
        {
            { "plain", 1 },
            { "a\"b", 2 },
            { "line\nbreak", 3 },
            { "\u2028", 4 },
        };

        string json = _serializer.SerializeCanonical(value);

        Assert.Equal("{\"a\\\"b\":2,\"line\\nbreak\":3,\"plain\":1,\"\\u2028\":4}", json);
    }

    [Fact]
    public void CanonicalJson_EnumsRepeatedOrUndefined_KeepTheirFormat()
    {
        List<object> value = new List<object> { CharacterFaction.Player, CharacterFaction.Player, (CharacterFaction)99, CharacterFaction.Citizen };

        string json = _serializer.SerializeCanonical(value);

        Assert.Equal("[\"Player\",\"Player\",99,\"Citizen\"]", json);
    }
}
