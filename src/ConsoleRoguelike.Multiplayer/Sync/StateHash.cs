using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.Multiplayer.Serialization;
using System.Security.Cryptography;
using System.Text;

namespace ConsoleRoguelike.Multiplayer.Sync;

/// <summary>
/// A short hash of a <see cref="SyncScope"/> and the world's progress. The server sends it with each update, and the client
/// compares it with the hash of its own copy. Placements and piles are sorted and the JSON keys too, so the order things were
/// added in doesn't matter. Visibility isn't hashed: each client computes it.
/// </summary>
public static class StateHash
{
    //In characters: the hash is fed in pieces of this size.
    private const int WriterBufferSize = 4 * 1024;
    private static readonly Encoding _utf8WithoutBom = new UTF8Encoding(false);

    public static string Compute(StateCapture scope, WorldProgressState progress, StateJsonSerializer serializer)
    {
        object canonical = new
        {
            Progress = progress,
            Maps = scope.Maps.OrderBy(x => x.Id).Select(x => new
            {
                x.Id,
                x.Tiles,
                x.NameId,
                x.PopulationRules,
                x.Premises,
                x.HasDaylight,
                x.IsWilderness,
                x.DepletedResources,
                x.LitInterior,
                Inhabitants = x.Inhabitants.OrderBy(inhabitant => inhabitant.Id).ToList(),
                Piles = x.ItemPiles.OrderBy(pile => pile.Position.X).ThenBy(pile => pile.Position.Y).ToList(),
            }).ToList(),
            Entities = scope.Entities.OrderBy(x => x.Id).ToList(),
        };

        using IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using (StreamWriter writer = new StreamWriter(new HashingStream(hash), _utf8WithoutBom, WriterBufferSize))
        {
            serializer.WriteCanonical(writer, canonical);
        }
        return Convert.ToHexString(hash.GetHashAndReset(), 0, 8);
    }
}
