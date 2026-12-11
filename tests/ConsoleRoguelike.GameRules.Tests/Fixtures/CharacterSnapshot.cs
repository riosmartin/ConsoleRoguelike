namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// Captures every stat and resource maximum of a character so tests can assert exactly which ones changed.
/// </summary>
public class CharacterSnapshot
{
    public Dictionary<CharacterStat, float> Stats { get; }
    public Dictionary<CharacterResource, int> ResourceMaxValues { get; }

    public CharacterSnapshot(Character character)
    {
        Stats = Enum.GetValues<CharacterStat>().ToDictionary(x => x, character.GetStat);
        ResourceMaxValues = Enum.GetValues<CharacterResource>().ToDictionary(x => x, character.GetResourceMaxValue);
    }

    public Dictionary<CharacterStat, float> GetStatDifferences(CharacterSnapshot after)
    {
        return Stats.Where(x => after.Stats[x.Key] != x.Value)
                    .ToDictionary(x => x.Key, x => after.Stats[x.Key] - x.Value);
    }

    public Dictionary<CharacterResource, int> GetResourceMaxValueDifferences(CharacterSnapshot after)
    {
        return ResourceMaxValues.Where(x => after.ResourceMaxValues[x.Key] != x.Value)
                                .ToDictionary(x => x.Key, x => after.ResourceMaxValues[x.Key] - x.Value);
    }
}
