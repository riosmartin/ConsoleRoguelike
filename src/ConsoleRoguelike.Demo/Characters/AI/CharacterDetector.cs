using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// Decides which characters an NPC reacts to: the ones it is hostile to, and the ones that match any of its rules.
/// </summary>
public class CharacterDetector
{
    private readonly DetectionRule[] _rules;

    public CharacterDetector(params DetectionRule[] rules)
    {
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
    }

    /// <summary>
    /// Whether it is a kind of character to react to, no matter where it is.
    /// </summary>
    public bool IsRelevant(Character performer, Character character, World world)
    {
        return performer.IsHostileTo(character, world) || _rules.Any(x => x.Condition(character));
    }

    /// <summary>
    /// The characters to react to that are in sight and close enough, starting from the nearest one.
    /// </summary>
    public List<Character> Detect(Character performer, World world)
    {
        return world.GetVisibleCharacters(performer)
                    .Where(x => performer.IsHostileTo(x, world) || _rules.Any(rule => rule.Condition(x) && IsCloseEnough(rule, GetDistance(performer, x, world))))
                    .OrderBy(x => GetDistance(performer, x, world))
                    .ThenByDescending(x => performer.IsHostileTo(x, world))
                    .ToList();
    }

    private static bool IsCloseEnough(DetectionRule rule, double distance)
    {
        return rule.Distance is null || distance <= rule.Distance;
    }

    private static double GetDistance(Character performer, Character character, World world)
    {
        return world.CurrentMap.GetInhabitantPosition(performer).Distance(world.CurrentMap.GetInhabitantPosition(character));
    }
}
