using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.AI;

public interface AIBehavior
{
    /// <summary>
    /// The action to perform now, or null if this behavior has nothing to do, so the next one is asked.
    /// </summary>
    public CharacterAction GetAction(Character performer, World world);
    public void OnPlayerLeftMap();
}
