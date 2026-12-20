using ConsoleRoguelike.Multiplayer.Server;
using SadConsole.Input;
using ConsoleRoguelike.Application.Screens.Main;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// The host's panel with the players asking to join: their name and address, and the keys to accept, reject or ban the first one.
/// It doesn't stop the game: the requests wait until the host answers.
/// </summary>
public class JoinRequestsScreen : MarginContainer
{
    public const int PanelWidth = 52;
    private const int ShownRequests = 4;

    private readonly HostJoinRequests _joinRequests;
    private List<PendingJoinRequest> _shown;

    public bool HasRequests => _shown?.Count > 0;

    public JoinRequestsScreen(HostJoinRequests joinRequests) : base(GameTexts.Instance.Get("menu-requests-title"), new ScreenSurface(PanelWidth - 4, ShownRequests + 3))
    {
        _joinRequests = joinRequests ?? throw new ArgumentNullException(nameof(joinRequests));
        UseKeyboard = false;
        UseMouse = false;
        UpdateView();
    }

    /// <summary>
    /// Shows the requests waiting now. They arrive from the network, so the screen holding the panel calls this every frame.
    /// </summary>
    public void UpdateView()
    {
        List<PendingJoinRequest> pending = _joinRequests.Pending.ToList();
        if (_shown is not null && pending.SequenceEqual(_shown))
            return;

        _shown = pending;
        ContainedScreen.Clear();
        if (pending.Count == 0)
        {
            ContainedScreen.Print(0, 0, GameTexts.Instance.Get("menu-requests-none"), Color.Gray);
            return;
        }

        for (int i = 0; i < Math.Min(pending.Count, ShownRequests); i++)
        {
            Color color = i == 0 ? Color.White : Color.Gray;
            ContainedScreen.Print(0, i, Fit($"{pending[i].Request.PlayerName} ({pending[i].Request.RemoteAddress})"), color);
        }
        if (pending.Count > ShownRequests)
            ContainedScreen.Print(0, ShownRequests - 1, Fit(GameTexts.Instance.Get("menu-requests-more", ("count", pending.Count - ShownRequests + 1))), Color.Gray);

        ContainedScreen.Print(0, ShownRequests + 1, GameTexts.Instance.Get("menu-requests-keys"), Color.Yellow);
    }

    private string Fit(string text)
    {
        return text.Length <= ContainedScreen.Width ? text : text.Substring(0, ContainedScreen.Width);
    }

    /// <summary>
    /// Accepts, rejects or bans the first request, with F1, F2 or F3.
    /// </summary>
    public bool HandleKeyboard(Keyboard keyboard)
    {
        PendingJoinRequest first = _joinRequests.Pending.FirstOrDefault();
        if (first is null)
            return false;

        if (keyboard.IsKeyPressed(GameplayKeyBindings.AcceptJoin.Key))
            _joinRequests.Accept(first);
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.RejectJoin.Key))
            _joinRequests.Reject(first);
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.BanJoin.Key))
            _joinRequests.Ban(first);
        else
            return false;

        UpdateView();
        return true;
    }
}
