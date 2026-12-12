using System.Text;

namespace ConsoleRoguelike.Networking.Tests.Messages;

public class JsonMessageSerializerTests
{
    private readonly JsonMessageSerializer _serializer = NetworkTestSetup.Serializer();

    private string Json(object message)
    {
        return Encoding.UTF8.GetString(_serializer.Serialize(message));
    }

    private object Parse(string json)
    {
        return _serializer.Deserialize(Encoding.UTF8.GetBytes(json));
    }

    public static TheoryData<object> Messages()
    {
        return new TheoryData<object>
        {
            new Hello(3, "build", "Ana"),
            new AwaitingApproval(),
            new Welcome(4),
            new Rejected(RejectionReason.Banned),
            new Ping(),
            new Pong(),
            new Disconnect("Bye"),
            new Chat("Hi"),
        };
    }

    [Theory]
    [MemberData(nameof(Messages))]
    public void Messages_RoundTrip(object message)
    {
        Assert.Equal(message, _serializer.Deserialize(_serializer.Serialize(message)));
    }

    [Fact]
    public void Message_IsAnEnvelopeWithItsTypeAndBody()
    {
        Assert.Equal("{\"type\":\"Welcome\",\"body\":{\"PlayerId\":4}}", Json(new Welcome(4)));
        Assert.Equal("{\"type\":\"Rejected\",\"body\":{\"Reason\":\"Banned\"}}", Json(new Rejected(RejectionReason.Banned)));
    }

    [Fact]
    public void UnregisteredMessages_CantBeSent()
    {
        Assert.Throws<ArgumentException>(() => _serializer.Serialize(new Unregistered(1)));
    }

    [Fact]
    public void RegisteringATypeOrANameTwice_Throws()
    {
        MessageTypes types = new MessageTypes();

        Assert.Throws<ArgumentException>(() => types.Register<Welcome>());
        Assert.Throws<ArgumentException>(() => types.Register<Chat>("Welcome"));
        Assert.Equal(typeof(Chat), types.Register<Chat>("Talk").GetType("Talk"));
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{\"type\":\"Unregistered\",\"body\":{\"Value\":1}}")]
    [InlineData("{\"body\":{}}")]
    [InlineData("{\"type\":\"Welcome\"}")]
    [InlineData("{\"type\":\"Welcome\",\"body\":{\"PlayerId\":\"many\"}}")]
    [InlineData("{\"type\":\"Welcome\",\"body\":null}")]
    public void InvalidMessages_AreProtocolErrors(string json)
    {
        Assert.Throws<ProtocolException>(() => Parse(json));
    }

    [Fact]
    public void TypeMetadataInTheBody_IsIgnored()
    {
        object message = Parse("{\"type\":\"Chat\",\"body\":{\"$type\":\"System.IO.FileInfo, System.IO.FileSystem\",\"Text\":\"Hi\"}}");

        Assert.Equal(new Chat("Hi"), message);
    }
}
