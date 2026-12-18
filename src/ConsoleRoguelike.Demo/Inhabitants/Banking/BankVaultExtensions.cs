using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Inhabitants.Banking;

public static class BankVaultExtensions
{
    /// <summary>
    /// Whether that character can use the stash now: the vault is on the map, as it can be left behind, and the city doesn't want
    /// the character.
    /// </summary>
    public static bool Serves(this BankVault vault, Character customer, World world)
    {
        return world.CurrentMap.InhabitantExists(vault) && !Lindernix.IsWanted(customer, world)
            && !world.IsServiceClosed(vault);
    }
}
