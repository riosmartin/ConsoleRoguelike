using System.Reflection;

namespace ConsoleRoguelike.Multiplayer.Tests.Serialization;

/// <summary>
/// Actions and events sent between the server and a client: every entity and map they refer to travels as its network id,
/// and the receiver resolves it in its own copy of the world.
/// </summary>
public class MessageJsonTests
{
    private readonly StateJsonSerializer _serializer = new StateJsonSerializer(DemoContent.TypeNames);
    private readonly MessageTestWorld _server = new MessageTestWorld();
    private readonly WorldState _serverState;
    private readonly NetworkIds _serverIds;
    private readonly StateCapture _client;
    private readonly NetworkIds _clientIds;

    public MessageJsonTests()
    {
        _serverState = _server.World.CaptureState();
        _serverIds = NetworkIds.FromState(_serverState);

        //The client restores the server's snapshot and numbers it the same way.
        World clientWorld = World.RestoreState(_serializer.DeserializeWorld(_serializer.SerializeWorld(_serverState)), _server.World.Properties);
        _client = new StateCapture();
        _client.AddMaps(clientWorld.CurrentMap);
        foreach (PlayerCharacter player in clientWorld.Players)
        {
            _client.AddEntity(player);
        }
        _clientIds = NetworkIds.FromState(clientWorld.CaptureState());
    }

    // Throwing is excluded from testing (docs/Architecture.md §10).
    private static readonly Type[] Excluded = { typeof(ThrowItemAction), typeof(ItemThrowEvent) };

    public static TheoryData<Type> MessageTypes()
    {
        TheoryData<Type> data = new TheoryData<Type>();
        IEnumerable<Type> types = new[] { typeof(World).Assembly, DemoContent.Assembly }
            .SelectMany(x => x.GetTypes())
            .Where(x => !x.IsAbstract && x.IsClass && (typeof(CharacterAction).IsAssignableFrom(x) || typeof(Event).IsAssignableFrom(x)))
            .Where(x => !Excluded.Contains(x))
            .OrderBy(x => x.Name);
        foreach (Type type in types)
        {
            data.Add(type);
        }
        return data;
    }

    private object CreateMessage(Type type)
    {
        ConstructorInfo constructor = type.GetConstructors().OrderByDescending(x => x.GetParameters().Length).First();
        return constructor.Invoke(constructor.GetParameters().Select(x => _server.ValueFor(x.ParameterType)).ToArray());
    }

    [Theory]
    [MemberData(nameof(MessageTypes))]
    public void EveryMessage_SentByTheServer_IsTheSameOnTheClient(Type messageType)
    {
        object message = CreateMessage(messageType);
        Type baseType = typeof(CharacterAction).IsAssignableFrom(messageType) ? typeof(CharacterAction) : typeof(Event);

        string json = _serializer.SerializeMessage(message, _serverIds);
        MethodInfo deserialize = typeof(StateJsonSerializer).GetMethod(nameof(StateJsonSerializer.DeserializeMessage)).MakeGenericMethod(baseType);
        object received = deserialize.Invoke(_serializer, new object[] { json, _clientIds, _client });

        Assert.IsType(messageType, received);
        Assert.Equal(json, _serializer.SerializeMessage(received, _clientIds));
        foreach (Entity entity in messageType.GetProperties().Select(x => x.GetValue(received)).OfType<Entity>())
        {
            Assert.Same(_client.ResolveEntity(entity.Id), entity);
        }
    }

    [Fact]
    public void WalkAndWalkedEvent_AreCompact()
    {
        int heroId = _serverIds.GetId(_server.Hero.Id);

        Assert.Equal("{\"$t\":\"WalkAction\",\"direction\":[1,0]}", _serializer.SerializeMessage(new WalkAction(new Point(1, 0)), _serverIds));
        Assert.Equal($"{{\"$t\":\"CharacterWalkedEvent\",\"character\":{{\"$e\":{heroId}}},\"previousPosition\":[1,1],\"newPosition\":[2,1]}}",
                     _serializer.SerializeMessage(new CharacterWalkedEvent(_server.Hero, new Point(1, 1), new Point(2, 1)), _serverIds));
    }

    [Fact]
    public void ItemsAndMaps_AreSentAsNetworkIds()
    {
        Item item = _server.HeroItems[0];

        string json = _serializer.SerializeMessage(new DropItemsAction(new List<Item> { item }), _serverIds);
        DropItemsAction received = _serializer.DeserializeMessage<CharacterAction>(json, _clientIds, _client) as DropItemsAction;

        Assert.Contains($"{{\"$e\":{_serverIds.GetId(item.Id)}}}", json);
        Assert.Same(_client.ResolveEntity(item.Id), Assert.Single(received.Items));
    }

    [Fact]
    public void AMessageReferringToAnEntityWithoutNetworkId_CantBeSent()
    {
        Hero stranger = new Hero(Guid.NewGuid(), "Stranger", 100);

        Assert.Throws<KeyNotFoundException>(() => _serializer.SerializeMessage(new CharacterDiedEvent(stranger), _serverIds));
    }

    [Fact]
    public void AimingAtNobody_IsStillNobodyOnTheOtherSide()
    {
        string json = _serializer.SerializeMessage(new MeleeAttackAction(new Point(2, 3)), _serverIds);

        MeleeAttackAction received = (MeleeAttackAction)_serializer.DeserializeMessage<CharacterAction>(json, _clientIds, _client);

        Assert.Null(received.IntendedTarget);
        Assert.Equal(new Point(2, 3), received.Target);
    }
}
