using ConsoleRoguelike.Networking.Messages;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// Reading what the player wrote in the menus, and the texts for why joining failed.
/// </summary>
public static class MenuInput
{
    public const int MaxNameLength = 20;

    public static bool TryGetName(string text, out string name, out string error)
    {
        name = (text ?? string.Empty).Trim();
        error = name.Length == 0 ? GameTexts.Instance.Get("menu-name-missing") : null;
        return error is null;
    }

    public static bool TryGetPort(string text, out int port, out string error)
    {
        bool valid = int.TryParse((text ?? string.Empty).Trim(), out port) && port >= 1 && port <= 65535;
        error = valid ? null : GameTexts.Instance.Get("menu-port-invalid");
        return valid;
    }

    public static string GetRejectionText(RejectionReason? reason)
    {
        string key = reason switch
        {
            RejectionReason.DifferentProtocol or RejectionReason.DifferentBuild => "menu-rejected-version",
            RejectionReason.InvalidName => "menu-rejected-invalid-name",
            RejectionReason.NameInUse => "menu-rejected-name-in-use",
            RejectionReason.GameFull => "menu-rejected-full",
            RejectionReason.GameAlreadyStarted => "menu-rejected-already-started",
            RejectionReason.Declined => "menu-rejected-declined",
            RejectionReason.Banned => "menu-rejected-banned",
            _ => "menu-rejected-unknown",
        };
        return GameTexts.Instance.Get(key);
    }
}
