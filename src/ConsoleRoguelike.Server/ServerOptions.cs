using ConsoleRoguelike.Networking.Discovery;

namespace ConsoleRoguelike.Server;

/// <summary>
/// How the dedicated server runs, from its command line: the TCP port players join on, the UDP port it is announced on in the local
/// network (or not announced), the name it is announced with, whether everyone not banned joins without asking, a save to play,
/// and the folder with the saves and the ban list.
/// </summary>
public record ServerOptions
{
    public const int DefaultPort = 47700;
    public const string DefaultName = "Dedicated server";

    public static readonly string Usage = string.Join(Environment.NewLine, new[]
    {
        "Usage: ConsoleRoguelike.Server [options]",
        "  --port <port>       TCP port players join on (default 47700)",
        "  --lan-port <port>   UDP port the game is announced on in the local network (default 47701)",
        "  --no-lan            Don't announce the game in the local network",
        "  --name <name>       Name the game is announced with (default \"Dedicated server\")",
        "  --accept-all        Let everyone who isn't banned join without asking",
        "  --load <save>       Play this save instead of a new world: only its players can join",
        "  --saves <folder>    Folder with the saves and bans.json (default: \"saves\", next to the logs)",
        "  --help              Show this text",
    });

    public int Port { get; init; } = DefaultPort;
    public int LanPort { get; init; } = DiscoverySettings.DefaultPort;
    public bool AnnounceOnLan { get; init; } = true;
    public string Name { get; init; } = DefaultName;
    public bool AcceptEveryone { get; init; }
    public string LoadSave { get; init; }
    public string SavesDirectory { get; init; }
    public bool ShowHelp { get; init; }

    public static bool TryParse(string[] args, out ServerOptions options, out string error)
    {
        options = new ServerOptions();
        error = null;
        for (int i = 0; i < args.Length; i++)
        {
            string option = args[i];
            switch (option)
            {
                case "--port":
                case "--lan-port":
                    if (!TryGetValue(args, ref i, out string text) || !int.TryParse(text, out int port) || port < 0 || port > 65535)
                    {
                        error = $"{option} needs a port from 0 to 65535";
                        return false;
                    }
                    options = option == "--port" ? options with { Port = port } : options with { LanPort = port };
                    break;
                case "--no-lan":
                    options = options with { AnnounceOnLan = false };
                    break;
                case "--accept-all":
                    options = options with { AcceptEveryone = true };
                    break;
                case "--help":
                    options = options with { ShowHelp = true };
                    break;
                case "--name":
                case "--load":
                case "--saves":
                    if (!TryGetValue(args, ref i, out string value) || string.IsNullOrWhiteSpace(value))
                    {
                        error = $"{option} needs a value";
                        return false;
                    }
                    options = option switch
                    {
                        "--name" => options with { Name = value.Trim() },
                        "--load" => options with { LoadSave = value.Trim() },
                        _ => options with { SavesDirectory = value },
                    };
                    break;
                default:
                    error = $"Unknown option '{option}'";
                    return false;
            }
        }
        return true;
    }

    private static bool TryGetValue(string[] args, ref int index, out string value)
    {
        value = index + 1 < args.Length ? args[index + 1] : null;
        if (value is null || value.StartsWith("--"))
            return false;
        index++;
        return true;
    }
}
