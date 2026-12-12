using Newtonsoft.Json;

namespace ConsoleRoguelike.Multiplayer.Server;

/// <summary>
/// The addresses the host banned, kept in a JSON file so they stay banned in later games (without a file, only in memory).
/// Thread safe: join requests are checked on network threads.
/// </summary>
public class BanList
{
    private readonly object _lock = new object();
    private readonly string _path;
    private readonly SortedSet<string> _addresses = new SortedSet<string>(StringComparer.Ordinal);

    public BanList(string path = null)
    {
        _path = path;
        if (_path is not null && File.Exists(_path))
            _addresses.UnionWith(JsonConvert.DeserializeObject<List<string>>(File.ReadAllText(_path)) ?? new List<string>());
    }

    public IReadOnlyList<string> Addresses
    {
        get { lock (_lock) return _addresses.ToList(); }
    }

    public bool Contains(string address)
    {
        lock (_lock) return _addresses.Contains(address);
    }

    public void Ban(string address)
    {
        lock (_lock)
        {
            if (_addresses.Add(address))
                Save();
        }
    }

    public void Unban(string address)
    {
        lock (_lock)
        {
            if (_addresses.Remove(address))
                Save();
        }
    }

    private void Save()
    {
        if (_path is null)
            return;

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path)));
        File.WriteAllText(_path, JsonConvert.SerializeObject(_addresses.ToList(), Formatting.Indented));
    }
}
