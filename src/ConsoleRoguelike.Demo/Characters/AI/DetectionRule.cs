using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// A kind of character that an NPC reacts to, and how close it has to be. Without a distance, it is enough to see it.
/// </summary>
public class DetectionRule
{
    public Func<Character, bool> Condition { get; }
    public int? Distance { get; }

    public DetectionRule(Func<Character, bool> condition, int? distance = null)
    {
        Condition = condition ?? throw new ArgumentNullException(nameof(condition));
        Distance = distance;
    }
}
