using ConsoleRoguelike.Application.Presentation.Identities.Characters.Attributes;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Stats;
using ConsoleRoguelike.GameRules.Characters.Mutators;

namespace ConsoleRoguelike.Application.Screens.Utils;

public static class CharacterMutatorExtensions
{
    public static string GetString(this CharacterMutator mutator)
    {
        if (mutator is BonusSkillMutator skillMutator)
        {
            SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(skillMutator.Skill);
            return GetString(skillMutator.Value, skillIdentity.Name);
        }
            

        if (mutator is AttributeMutator attributeMutator)
        {
            CharacterAttributeIdentity attributeIdentity = GameIdentities.Instance.CharacterAttributeIdentityProvider.Get(attributeMutator.Attribute);
            return GetString(attributeMutator.Value, attributeIdentity.Name);
        }

        if (mutator is CurrentResourceValueMutator currentResourceValueMutator)
        {
            CharacterResourceIdentity resourceIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(currentResourceValueMutator.Resource);
            return GetString(currentResourceValueMutator.Value, resourceIdentity.Name);
        }
            
        if (mutator is MaxResourceValueMutator maxResourceValueMutator)
        {
            CharacterResourceIdentity resourceIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(maxResourceValueMutator.Resource);
            return GetString(maxResourceValueMutator.Value, resourceIdentity.Name);
        }

        if (mutator is StatMutator statMutator)
        {
            StatIdentity statIdentity = GameIdentities.Instance.StatIdentityProvider.Get(statMutator.Stat);
            return GetString(statMutator.Value, statIdentity.Name);
        }

        throw new Exception($"Mutator {mutator.GetType()} could not be found");
    }

    private static string GetString(float value, string name)
    {
        return GameTexts.Instance.Get("ui-mutator", ("value", GameTexts.Instance.FormatDecimal(value, "+0.##;-0.##;0")), ("name", name));
    }

    public static Color GetTextColor(this CharacterMutator mutator)
    {
        if (mutator is BonusSkillMutator skillMutator)
            return skillMutator.Value > 0 ? Color.AnsiGreenBright : Color.AnsiRedBright;

        if (mutator is AttributeMutator attributeMutator)
            return attributeMutator.Value > 0 ? Color.AnsiGreenBright : Color.AnsiRedBright;

        if (mutator is CurrentResourceValueMutator currentResourceValueMutator)
            return currentResourceValueMutator.Value > 0 ? Color.AnsiGreenBright : Color.AnsiRedBright;

        if (mutator is MaxResourceValueMutator maxResourceValueMutator)
            return maxResourceValueMutator.Value > 0 ? Color.AnsiGreenBright : Color.AnsiRedBright;

        if (mutator is StatMutator statMutator)
            return statMutator.Value > 0 ? Color.AnsiGreenBright : Color.AnsiRedBright;

        throw new Exception($"Mutator {mutator.GetType()} could not be found");
    }

}