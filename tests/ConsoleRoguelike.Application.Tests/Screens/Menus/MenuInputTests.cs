using ConsoleRoguelike.Application.Screens.Menus;
using ConsoleRoguelike.Networking.Messages;

namespace ConsoleRoguelike.Application.Tests.Screens.Menus;

public class MenuInputTests
{
    [Theory]
    [InlineData("Ana", "Ana")]
    [InlineData("  Ana  ", "Ana")]
    public void TryGetName_TrimsTheName(string text, string expected)
    {
        Assert.True(MenuInput.TryGetName(text, out string name, out string error));
        Assert.Equal(expected, name);
        Assert.Null(error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void TryGetName_Empty_IsAnError(string text)
    {
        Assert.False(MenuInput.TryGetName(text, out _, out string error));
        Assert.Equal("Write your name", error);
    }

    [Theory]
    [InlineData("1", 1)]
    [InlineData(" 47700 ", 47700)]
    [InlineData("65535", 65535)]
    public void TryGetPort_ValidPort_IsRead(string text, int expected)
    {
        Assert.True(MenuInput.TryGetPort(text, out int port, out string error));
        Assert.Equal(expected, port);
        Assert.Null(error);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("65536")]
    [InlineData("-5")]
    [InlineData("port")]
    [InlineData(null)]
    public void TryGetPort_InvalidPort_IsAnError(string text)
    {
        Assert.False(MenuInput.TryGetPort(text, out _, out string error));
        Assert.Equal("The port must be a number from 1 to 65535", error);
    }

    [Fact]
    public void GetRejectionText_EveryReason_HasItsOwnText()
    {
        List<string> texts = Enum.GetValues<RejectionReason>().Select(x => MenuInput.GetRejectionText(x)).ToList();

        Assert.All(texts, x => Assert.False(string.IsNullOrWhiteSpace(x)));
        Assert.Equal("The host didn't let you in", MenuInput.GetRejectionText(RejectionReason.Declined));
        Assert.Equal("The host banned you from their games", MenuInput.GetRejectionText(RejectionReason.Banned));
        Assert.Equal("Couldn't connect to the game", MenuInput.GetRejectionText(null));
    }
}
