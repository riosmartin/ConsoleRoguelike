using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.GameRules.Tests.States;

/// <summary>
/// The captured form of values (<see cref="StateValues"/>) and how they are restored, from in-memory captures and from the looser
/// values a text format gives back.
/// </summary>
public class StateValuesTests
{
    private readonly TestPlayer _player = new TestPlayer("Player");
    private readonly TileMap _map = new TileMap(new Tile[3, 3]);
    private readonly TestResolver _resolver;

    public StateValuesTests()
    {
        _resolver = new TestResolver(_player, _map);
    }

    private object RoundTrip(object value, Type type)
    {
        return StateValues.Restore(StateValues.Capture(value), type, _resolver);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(2.5f)]
    [InlineData("text")]
    [InlineData(true)]
    [InlineData(CharacterResource.Food)]
    public void SimpleValues_AreKeptAsTheyAre(object value)
    {
        Assert.Same(value, StateValues.Capture(value));
        Assert.Equal(value, RoundTrip(value, value.GetType()));
    }

    [Fact]
    public void GuidsAndPoints_AreKeptAsTheyAre()
    {
        Guid id = Guid.NewGuid();

        Assert.Equal(id, RoundTrip(id, typeof(Guid)));
        Assert.Equal(new Point(3, 4), RoundTrip(new Point(3, 4), typeof(Point)));
    }

    [Fact]
    public void Entities_AreCapturedAsReferencesAndReported()
    {
        List<Entity> reported = new List<Entity>();

        object captured = StateValues.Capture(_player, reported.Add);

        Assert.Equal(new EntityReference(_player.Id), captured);
        Assert.Same(_player, Assert.Single(reported));
        Assert.Same(_player, StateValues.Restore(captured, typeof(Character), _resolver));
    }

    [Fact]
    public void Maps_AreCapturedAsReferences()
    {
        Assert.Equal(new MapReference(_map.Id), StateValues.Capture(_map));
        Assert.Same(_map, RoundTrip(_map, typeof(TileMap)));
    }

    [Fact]
    public void ValueObjects_AreCapturedWithTheArgumentsOfTheirConstructor()
    {
        ValueState captured = Assert.IsType<ValueState>(StateValues.Capture(new AttributeMutator(CharacterAttribute.Agility, 3)));

        Assert.Equal(typeof(AttributeMutator).FullName, captured.Type);
        Assert.Equal(CharacterAttribute.Agility, captured.Arguments["attribute"]);
        Assert.Equal(3, captured.Arguments["value"]);
        AttributeMutator restored = Assert.IsType<AttributeMutator>(StateValues.Restore(captured, typeof(CharacterMutator), _resolver));
        Assert.Equal(CharacterAttribute.Agility, restored.Attribute);
        Assert.Equal(3, restored.Value);
    }

    [Fact]
    public void ValueObjects_UseTheLongestConstructorThatMatchesTheirProperties()
    {
        AttackResult restored = (AttackResult)RoundTrip(new AttackResult(AttackResultType.Dodged, 0), typeof(AttackResult));

        Assert.Equal(AttackResultType.Dodged, restored.Type);
    }

    [Fact]
    public void ValueObjects_WithoutAMatchingConstructor_CantBeCaptured()
    {
        Assert.Throws<NotSupportedException>(() => StateValues.Capture(new UncapturableValue(1)));
        //Nor the next time, as what is found of each type is kept.
        Assert.Throws<NotSupportedException>(() => StateValues.Capture(new UncapturableValue(2)));
    }

    [Fact]
    public void ValueObjects_OfTheSameType_AreCapturedWithTheirOwnValues()
    {
        AttributeMutator first = (AttributeMutator)RoundTrip(new AttributeMutator(CharacterAttribute.Agility, 3), typeof(AttributeMutator));
        AttributeMutator second = (AttributeMutator)RoundTrip(new AttributeMutator(CharacterAttribute.Vitality, 7), typeof(AttributeMutator));

        Assert.Equal(new object[] { CharacterAttribute.Agility, 3 }, ((ValueState)StateValues.Capture(first)).Arguments.Values);
        Assert.Equal(new object[] { CharacterAttribute.Vitality, 7 }, ((ValueState)StateValues.Capture(second)).Arguments.Values);
    }

    [Fact]
    public void Resources_KeepTheirCurrentAndMaxValues()
    {
        ResourceI restored = (ResourceI)RoundTrip(new ResourceI(-20, 100, true), typeof(ResourceI));

        Assert.Equal(-20, restored.CurrentValue);
        Assert.Equal(100, restored.MaxValue);
        Assert.True(restored.AllowNegative);
    }

    [Fact]
    public void ItemContainers_KeepTheirItems()
    {
        Item item = TestItems.Create();
        _resolver.Add(item);

        ItemContainer restored = (ItemContainer)RoundTrip(new ItemContainer(new List<Item> { item }), typeof(ItemContainer));

        Assert.Same(item, Assert.Single(restored.Items));
    }

    [Fact]
    public void Dialogs_KeepTheirInterlocutorAndPage()
    {
        ConversationPage otherPage = new ConversationPage(new List<ConversationChoice>());
        TestHumanoid interlocutor = new TestHumanoid(conversation: new Conversation(new ConversationPage(new List<ConversationChoice> { new TestConversationChoice() })));
        _resolver.Add(interlocutor);
        Dialog dialog = new Dialog(interlocutor);
        dialog.SetPage(otherPage, new EventBag());

        Dialog restored = (Dialog)RoundTrip(dialog, typeof(Dialog));

        Assert.Same(interlocutor, restored.Interlocutor);
        Assert.Empty(restored.CurrentPage.Choices);
    }

    [Fact]
    public void ListsAndDictionaries_AreRestoredAsTheRequestedCollections()
    {
        Dictionary<CharacterResource, int> dictionary = new Dictionary<CharacterResource, int> { { CharacterResource.Hp, 1 }, { CharacterResource.Food, 2 } };

        Dictionary<string, object> captured = Assert.IsType<Dictionary<string, object>>(StateValues.Capture(dictionary));

        Assert.Equal(new[] { "Hp", "Food" }, captured.Keys);
        Assert.Equal(dictionary, RoundTrip(dictionary, typeof(Dictionary<CharacterResource, int>)));
        Assert.Equal(new[] { 1, 2 }, RoundTrip(new List<int> { 1, 2 }, typeof(int[])));
        Assert.Equal(new[] { _player }, RoundTrip(new List<PlayerCharacter> { _player }, typeof(IReadOnlyList<Character>)));
        Assert.Equal(new[] { 1, 2 }, ((HashSet<int>)RoundTrip(new List<int> { 1, 2 }, typeof(HashSet<int>))).OrderBy(x => x));
    }

    [Fact]
    public void LooseValuesFromATextFormat_AreConvertedToTheRequestedType()
    {
        Guid id = Guid.NewGuid();
        Dictionary<string, object> dictionary = new Dictionary<string, object> { { "Hp", 3L } };

        Assert.Equal(7, StateValues.Restore(7L, typeof(int), _resolver));
        Assert.Equal(2.5f, StateValues.Restore(2.5d, typeof(float), _resolver));
        Assert.Equal(CharacterResource.Food, StateValues.Restore("Food", typeof(CharacterResource), _resolver));
        Assert.Equal(id, StateValues.Restore(id.ToString(), typeof(Guid), _resolver));
        Assert.Equal(3, ((Dictionary<CharacterResource, int>)StateValues.Restore(dictionary, typeof(Dictionary<CharacterResource, int>), _resolver))[CharacterResource.Hp]);
        Assert.Equal(new List<int> { 1, 2 }, StateValues.Restore(new List<object> { 1L, 2L }, typeof(List<int>), _resolver));
    }

    [Fact]
    public void NullsAndMissingValueTypes_AreRestoredAsDefaults()
    {
        Assert.Null(StateValues.Restore(null, typeof(Character), _resolver));
        Assert.Equal(0, StateValues.Restore(null, typeof(int), _resolver));
        Assert.Null(StateValues.Restore(null, typeof(int?), _resolver));
        Assert.Equal(4, StateValues.Restore(4L, typeof(int?), _resolver));
    }

    [Fact]
    public void ARestoredValueOfTheWrongType_Throws()
    {
        Assert.Throws<InvalidCastException>(() => StateValues.Restore(new EntityReference(_player.Id), typeof(Item), _resolver));
        Assert.Throws<InvalidCastException>(() => StateValues.Restore("text", typeof(Point), _resolver));
    }

    [Fact]
    public void DictionariesWithUnsupportedKeys_CantBeCaptured()
    {
        Assert.Throws<NotSupportedException>(() => StateValues.Capture(new Dictionary<Point, int> { { new Point(1, 1), 1 } }));
    }

    private class TestResolver : StateResolver
    {
        private readonly Dictionary<Guid, Entity> _entities = new Dictionary<Guid, Entity>();
        private readonly TileMap _map;

        public TestResolver(Entity entity, TileMap map)
        {
            Add(entity);
            _map = map;
        }

        public void Add(Entity entity)
        {
            _entities.Add(entity.Id, entity);
        }

        public Entity ResolveEntity(Guid id)
        {
            return _entities[id];
        }

        public TileMap ResolveMap(Guid id)
        {
            return id == _map.Id ? _map : throw new KeyNotFoundException();
        }
    }
}
