namespace ConsoleRoguelike.Shared.Tests.Fixtures;

/// <summary>
/// A unique folder under the system temp path, deleted with everything inside when disposed.
/// Keeps file-writing tests away from the project's real "logs" folder.
/// </summary>
public sealed class TemporaryDirectory : IDisposable
{
    public string Path { get; }

    public TemporaryDirectory()
    {
        Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ConsoleRoguelikeTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path);
    }

    public string Combine(params string[] parts)
    {
        return System.IO.Path.Combine(new[] { Path }.Concat(parts).ToArray());
    }

    public void Dispose()
    {
        if (Directory.Exists(Path))
            Directory.Delete(Path, true);
    }
}
