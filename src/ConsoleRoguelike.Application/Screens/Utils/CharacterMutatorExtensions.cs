using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Attributes;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Skills;
using ConsoleRoguelike.GameRules.Characters.Mutators;

namespace ConsoleRoguelike.Application.Screens.Utils;

public static class CharacterMutatorExtensions
{
    public static string GetString(this CharacterMutator mutator)
    {
        if (mutator is SkillMutator skillMutator)
        {
            SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(skillMutator.Skill);
            return $"{(skillMutator.Value > 0 ? "+" : "")}{skillMutator.Value} {skillIdentity.Name}";
        }
            

        if (mutator is AttributeMutator attributeMutator)
        {
            CharacterAttributeIdentity attributeIdentity = GameIdentities.Instance.CharacterAttributeIdentityProvider.Get(attributeMutator.Attribute);
            return $"{(attributeMutator.Value > 0 ? "+" : "")}{attributeMutator.Value} {attributeIdentity.Name}";
        }

        if (mutator is CurrentResourceValueMutator currentResourceValueMutator)
        {
            CharacterResourceIdentity resourceIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(currentResourceValueMutator.Resource);
            return $"{(currentResourceValueMutator.Value > 0 ? "+" : "")}{currentResourceValueMutator.Value} {resourceIdentity.Name}";
        }
            

        if (mutator is MaxResourceValueMutator maxResourceValueMutator)
        {
            CharacterResourceIdentity resourceIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(maxResourceValueMutator.Resource);
            return $"{(maxResourceValueMutator.Value > 0 ? "+" : "")}{maxResourceValueMutator.Value} {resourceIdentity.Name}";
        }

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