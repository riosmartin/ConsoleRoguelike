using ConsoleRoguelike.GameRules.Characters.Mutators;

namespace ConsoleRoguelike.Application.Screens.Utils;

public static class CharacterMutatorExtensions
{
    public static string GetString(this CharacterMutator mutator)
    {
        if (mutator is SkillMutator skillMutator)
            return $"{(skillMutator.Value > 0 ? "+" : "")}{skillMutator.Value} {skillMutator.Skill}";

        if (mutator is AttributeMutator attributeMutator)
            return $"{(attributeMutator.Value > 0 ? "+" : "")}{attributeMutator.Value} {attributeMutator.Attribute}";

        if (mutator is CurrentResourceValueMutator currentResourceValueMutator)
            return $"{(currentResourceValueMutator.Value > 0 ? "+" : "")}{currentResourceValueMutator.Value} {currentResourceValueMutator.Resource}";

        if (mutator is MaxResourceValueMutator maxResourceValueMutator)
            return $"{(maxResourceValueMutator.Value > 0 ? "+" : "")}{maxResourceValueMutator.Value} {maxResourceValueMutator.Resource}";

        throw new Exception($"Mutator {mutator.GetType()} could not be found");
    }

    public static Color GetTextColor(this CharacterMutator mutator)
    {
        if (mutator is SkillMutator skillMutator)
            return skillMutator.Value > 0 ? Color.AnsiGreenBright : Color.AnsiRedBright;

        if (mutator is AttributeMutator attributeMutator)
            return attributeMutator.Value > 0 ? Color.AnsiGreenBright : Color.AnsiRedBright;

        if (mutator is CurrentResourceValueMutator currentResourceValueMutator)
            return currentResourceValueMutator.Value > 0 ? Color.AnsiGreenBright : Color.AnsiRedBright;

        if (mutator is MaxResourceValueMutator maxResourceValueMutator)
            return maxResourceValueMutator.Value > 0 ? Color.AnsiGreenBright : Color.AnsiRedBright;

        throw new Exception($"Mutator {mutator.GetType()} could not be found");
    }

}