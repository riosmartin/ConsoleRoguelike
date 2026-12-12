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
        error = name.Length == 0 ? "Write your name" : null;
        return error is null;
    }

    public static bool TryGetPort(string text, out int port, out string error)
    {
        bool valid = int.TryParse((text ?? string.Empty).Trim(), out port) && port >= 1 && port <= 65535;
        error = valid ? null : "The port must be a number from 1 to 65535";
        return valid;
    }

    public static string GetRejectionText(RejectionReason? reason)
    {
        return reason switch
        {
            RejectionReason.DifferentProtocol or RejectionReason.DifferentBuild => "The host plays a different version of the game",
            RejectionReason.InvalidName => "That name can't be used",
            RejectionReason.NameInUse => "Someone in the game already has that name",
            RejectionReason.GameFull => "The game is full",
            RejectionReason.GameAlreadyStarted => "The game already started, and you aren't one of its players",
            RejectionReason.Declined => "The host didn't let you in",
            RejectionReason.Banned => "The host banned you from their games",
            _ => "Couldn't connect to the game",
        };
    }
}
