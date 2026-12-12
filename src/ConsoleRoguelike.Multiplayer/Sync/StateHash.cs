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
    public static string Compute(StateCapture scope, WorldProgressState progress, StateJsonSerializer serializer)
    {
        object canonical = new
        {
            Progress = progress,
            Maps = scope.Maps.OrderBy(x => x.Id).Select(x => new
            {
                x.Id,
                x.Tiles,
                Inhabitants = x.Inhabitants.OrderBy(inhabitant => inhabitant.Id).ToList(),
                Piles = x.ItemPiles.OrderBy(pile => pile.Position.X).ThenBy(pile => pile.Position.Y).ToList(),
            }).ToList(),
            Entities = scope.Entities.OrderBy(x => x.Id).ToList(),
        };

        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(serializer.SerializeCanonical(canonical)));
        return Convert.ToHexString(hash, 0, 8);
    }
}
