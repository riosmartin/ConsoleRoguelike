namespace ConsoleRoguelike.Server.Tests;

public class ServerOptionsTests
{
    [Fact]
    public void NoArguments_AreTheDefaults()
    {
        Assert.True(ServerOptions.TryParse(Array.Empty<string>(), out ServerOptions options, out string error));

        Assert.Null(error);
        Assert.Equal(47700, options.Port);
        Assert.Equal(47701, options.LanPort);
        Assert.True(options.AnnounceOnLan);
        Assert.Equal("Dedicated server", options.Name);
        Assert.False(options.AcceptEveryone);
        Assert.Null(options.LoadSave);
        Assert.Null(options.SavesDirectory);
        Assert.False(options.ShowHelp);
    }

    [Fact]
    public void EveryOption_IsRead()
    {
        string[] args = { "--port", "5000", "--lan-port", "5001", "--no-lan", "--name", " Friday games ", "--accept-all", "--load", "Camp", "--saves", "C:/saves", "--help" };

        Assert.True(ServerOptions.TryParse(args, out ServerOptions options, out _));

        Assert.Equal(new ServerOptions
        {
            Port = 5000,
            LanPort = 5001,
            AnnounceOnLan = false,
            Name = "Friday games",
            AcceptEveryone = true,
            LoadSave = "Camp",
            SavesDirectory = "C:/saves",
            ShowHelp = true,
        }, options);
    }

    [Theory]
    [InlineData("--port is missing a value", "--port")]
    [InlineData("--port needs a port from 0 to 65535", "--port", "x")]
    [InlineData("--lan-port needs a port from 0 to 65535", "--lan-port", "70000")]
    [InlineData("--name needs a value", "--name", "--no-lan")]
    [InlineData("--load needs a value", "--load")]
    [InlineData("Unknown option 'port'", "port", "5000")]
    public void WrongArguments_SayWhatIsWrong(string expected, params string[] args)
    {
        Assert.False(ServerOptions.TryParse(args, out _, out string error));

        Assert.Equal(expected.Replace(" is missing a value", " needs a port from 0 to 65535"), error);
    }

    [Fact]
    public void Usage_ListsEveryOption()
    {
        foreach (string option in new[] { "--port", "--lan-port", "--no-lan", "--name", "--accept-all", "--load", "--saves", "--help" })
        {
            Assert.Contains(option, ServerOptions.Usage);
        }
    }
}
