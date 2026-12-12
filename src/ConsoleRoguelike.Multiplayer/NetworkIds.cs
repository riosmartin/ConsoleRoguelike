using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Multiplayer;

/// <summary>
/// Short ids for maps and entities on the wire, instead of their 36-character <see cref="Guid"/>s. The server and every client
/// assign them in the same order: the maps and then the entities of the full snapshot, and then each entity created later,
/// in the order the server announces them. Thread safe: messages are read on a network thread.
/// </summary>
public class NetworkIds
{
    private readonly object _lock = new object();
    private readonly Dictionary<Guid, int> _ids = new Dictionary<Guid, int>();
    private readonly List<Guid> _guids = new List<Guid>();

    public int Count
    {
        get { lock (_lock) return _guids.Count; }
    }

    /// <summary>
    /// The network ids of a full snapshot: its maps first, then its entities, in their order.
    /// </summary>
    public static NetworkIds FromState(WorldState state)
    {
        NetworkIds ids = new NetworkIds();
        ids.Reset(state.Maps.Select(x => x.Id).Concat(state.Entities.Select(x => x.Id)));
        return ids;
    }

    /// <summary>
    /// Every id, in network id order.
    /// </summary>
    public List<Guid> ToList()
    {
        lock (_lock) return new List<Guid>(_guids);
    }

    /// <summary>
    /// Forgets every id and numbers the given ones in order.
    /// </summary>
    public void Reset(IEnumerable<Guid> ids)
    {
        lock (_lock)
        {
            _ids.Clear();
            _guids.Clear();
            foreach (Guid id in ids)
            {
                AssignLocked(id);
            }
        }
    }

    /// <summary>
    /// The network id of the map or entity, giving it the next one if it has none yet.
    /// </summary>
    public int Assign(Guid id)
    {
        lock (_lock) return AssignLocked(id);
    }

    public bool Contains(Guid id)
    {
        lock (_lock) return _ids.ContainsKey(id);
    }

    public int GetId(Guid id)
    {
        lock (_lock) return _ids.TryGetValue(id, out int networkId) ? networkId : throw new KeyNotFoundException($"{id} has no network id");
    }

    public Guid GetGuid(int networkId)
    {
        lock (_lock) return networkId >= 0 && networkId < _guids.Count ? _guids[networkId] : throw new KeyNotFoundException($"No map or entity has the network id {networkId}");
    }

    private int AssignLocked(Guid id)
    {
        if (_ids.TryGetValue(id, out int networkId))
            return networkId;

        networkId = _guids.Count;
        _ids.Add(id, networkId);
        _guids.Add(id);
        return networkId;
    }
}
