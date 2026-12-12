using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace ConsoleRoguelike.Multiplayer;

/// <summary>
/// A short text that is the same only for the same build of the given assemblies (from their module version ids), so a client
/// only plays with a server that has exactly the same rules and content.
/// </summary>
public static class BuildFingerprints
{
    public static string Of(params Assembly[] assemblies)
    {
        string ids = string.Join(",", assemblies.Distinct().OrderBy(x => x.FullName).Select(x => x.ManifestModule.ModuleVersionId));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(ids)), 0, 8);
    }

    /// <summary>
    /// The fingerprint of a game: its rules, its content, and the networking that plays it. The game and a dedicated server with the
    /// same build get the same one.
    /// </summary>
    public static string OfGame(Assembly contentAssembly)
    {
        return Of(typeof(GameRules.Worlds.World).Assembly, contentAssembly, typeof(BuildFingerprints).Assembly, typeof(Networking.Client.NetworkClient).Assembly);
    }
}
