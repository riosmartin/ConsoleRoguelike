using ConsoleRoguelike.Application.Screens.Menus;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Multiplayer.Server;
using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Networking.Server;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Menus;

[Collection(SadConsoleCollection.Name)]
public class JoinRequestsScreenTests
{
    private readonly HostJoinRequests _requests = new HostJoinRequests(new BanList());
    private readonly JoinRequestsScreen _screen;

    public JoinRequestsScreenTests()
    {
        HeadlessGameHost.Start();
        _screen = new JoinRequestsScreen(_requests);
    }

    private Task<JoinDecision> Ask(string name, string address)
    {
        Task<JoinDecision> decision = _requests.DecideAsync(new JoinRequest(name, address), CancellationToken.None);
        _screen.UpdateView();
        return decision;
    }

    [Fact]
    public void Constructor_WithoutRequests_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new JoinRequestsScreen(null));
    }

    [Fact]
    public void NoRequests_SaysSo_AndIgnoresTheKeys()
    {
        Assert.False(_screen.HasRequests);
        Assert.Contains("Nobody is asking to join", ScreenText.All(_screen));
        Assert.False(_screen.HandleKeyboard(KeyboardInput.Press(Keys.F1)));
    }

    [Fact]
    public void Requests_ShowTheNameAndAddress_WithTheKeys()
    {
        Ask("Bo", "192.168.1.20");
        Ask("Cy", "192.168.1.21");

        string text = ScreenText.All(_screen);
        Assert.True(_screen.HasRequests);
        Assert.Contains("Bo (192.168.1.20)", text);
        Assert.Contains("Cy (192.168.1.21)", text);
        Assert.Contains("[F1] Accept [F2] Reject [F3] Ban", text);
    }

    [Fact]
    public async Task F1_AcceptsTheFirstRequest()
    {
        Task<JoinDecision> bo = Ask("Bo", "192.168.1.20");
        Task<JoinDecision> cy = Ask("Cy", "192.168.1.21");

        Assert.True(_screen.HandleKeyboard(KeyboardInput.Press(Keys.F1)));

        Assert.True((await bo).Accepted);
        Assert.False(cy.IsCompleted);
        Assert.DoesNotContain("Bo (", ScreenText.All(_screen));
    }

    [Fact]
    public async Task F2_RejectsTheFirstRequest()
    {
        Task<JoinDecision> bo = Ask("Bo", "192.168.1.20");

        _screen.HandleKeyboard(KeyboardInput.Press(Keys.F2));

        JoinDecision decision = await bo;
        Assert.False(decision.Accepted);
        Assert.Equal(RejectionReason.Declined, decision.RejectionReason);
        Assert.Empty(_requests.Bans.Addresses);
        Assert.False(_screen.HasRequests);
    }

    [Fact]
    public async Task F3_BansTheFirstRequestsAddress()
    {
        Task<JoinDecision> bo = Ask("Bo", "192.168.1.20");

        _screen.HandleKeyboard(KeyboardInput.Press(Keys.F3));

        Assert.Equal(RejectionReason.Banned, (await bo).RejectionReason);
        Assert.Equal(new[] { "192.168.1.20" }, _requests.Bans.Addresses);
    }

    [Fact]
    public void OtherKeys_AreNotHandled()
    {
        Ask("Bo", "192.168.1.20");

        Assert.False(_screen.HandleKeyboard(KeyboardInput.Press(Keys.D)));
        Assert.True(_screen.HasRequests);
    }
}
