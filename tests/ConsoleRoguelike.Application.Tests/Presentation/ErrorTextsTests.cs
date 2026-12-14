using System.Net.Sockets;
using ConsoleRoguelike.Application.Presentation;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Saves;
using ConsoleRoguelike.Networking.Connections;

namespace ConsoleRoguelike.Application.Tests.Presentation;

public class ErrorTextsTests
{
    //The width of the status line of the panel for saving.
    private const int MaxSaveErrorLength = 58;

    [Fact]
    public void EveryCharacterChoiceError_HasItsOwnText()
    {
        List<string> texts = Enum.GetValues<CharacterChoiceError>().Select(ErrorTexts.Get).ToList();

        Assert.Equal(texts.Count, texts.Distinct().Count());
    }

    [Fact]
    public void EverySaveGameError_HasItsOwnTextThatFitsItsPanel()
    {
        List<string> texts = Enum.GetValues<SaveGameError>().Select(ErrorTexts.Get).ToList();

        Assert.Equal(texts.Count, texts.Distinct().Count());
        Assert.All(texts, x => Assert.InRange(x.Length, 1, MaxSaveErrorLength));
    }

    [Theory]
    [InlineData(CloseReason.ClosedByPeer, DisconnectReasons.HostLeft, "The host left")]
    [InlineData(CloseReason.ClosedByPeer, DisconnectReasons.ServerStopped, "The server stopped")]
    [InlineData(CloseReason.ClosedByPeer, DisconnectReasons.ServerShuttingDown, "The server stopped")]
    [InlineData(CloseReason.ClosedByPeer, DisconnectReasons.PlaceTaken, "Someone took the name or the last place first")]
    [InlineData(CloseReason.ClosedByPeer, DisconnectReasons.AlreadyPlaying, "That player is already playing")]
    [InlineData(CloseReason.ClosedByPeer, DisconnectReasons.NotInSavedGame, "You aren't one of the saved game's players")]
    [InlineData(CloseReason.ClosedByPeer, "Something only the logs need", "The other side closed it")]
    [InlineData(CloseReason.ClosedByPeer, null, "The other side closed it")]
    [InlineData(CloseReason.ConnectionLost, "Technical details", "The other side can't be reached")]
    [InlineData(CloseReason.TimedOut, "Technical details", "The other side stopped answering")]
    [InlineData(CloseReason.ProtocolError, "Technical details", "Something unexpected was received")]
    [InlineData(CloseReason.ClosedLocally, "Technical details", "The other side closed it")]
    public void ConnectionClosures_AreToldWithoutTheirDetails(CloseReason reason, string detail, string expected)
    {
        Assert.Equal(expected, ErrorTexts.Get(new ConnectionClosure(reason, detail)));
    }

    [Theory]
    [InlineData(SocketError.AddressAlreadyInUse, "Another program is using it")]
    [InlineData(SocketError.AccessDenied, "The system doesn't allow it")]
    [InlineData(SocketError.NetworkDown, "It isn't available")]
    public void PortErrors_AreToldByTheirCode(SocketError error, string expected)
    {
        Assert.Equal(expected, ErrorTexts.Get(error));
    }

    [Fact]
    public void ActionResults_AreTold_AndTheOnesWithoutATextUseTheGeneralOne()
    {
        Hero hero = new Hero(Guid.NewGuid(), "Hero", 100, 100);

        Assert.Equal("You can't go there", ErrorTexts.Get(new InvalidMovementResult(new Point(1, 1))));
        Assert.Equal("That is too far away", ErrorTexts.Get(new OutOfRangeResult()));
        Assert.Equal("Food is already full", ErrorTexts.Get(new ResourceAlreadyFullResult(hero, CharacterResource.Food)));
        Assert.Equal("You can't do that", ErrorTexts.Get(new InvalidPerformerResult(hero)));
    }
}
