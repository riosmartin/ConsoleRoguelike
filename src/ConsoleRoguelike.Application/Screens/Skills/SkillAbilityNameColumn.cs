using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Skills;

public class SkillAbilityNameColumn : ListColumn<SkillWithAbilities, CharacterAbility>
{
    private readonly Character _character;
    public int Width { get; }

    public SkillAbilityNameColumn(int width, Character character)
    {
        Width = width;
        _character = character;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center("Skills & Abilities", Width));
    }

    public ColoredString GetParentContent(SkillWithAbilities parent)
    {
        SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(parent.Skill);
        string rawText = $" {skillIdentity.GetSymbolString()} [{_character.GetSkill(parent.Skill)}/100] {skillIdentity.Name}";
        rawText = $"{StringAlignment.Left(rawText, Width)}";
        return StringParsing.Parse(rawText);
    }

    public ColoredString GetChildContent(CharacterAbility child)
    {
        SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(child.ParentSkill);
        AbilityIdentity abilityIdentity = GameIdentities.Instance.AbilityIdentityProvider.Get(child);
        Color textColor = Color.AnsiWhite;
        if (_character.GetSkill(child.ParentSkill) < child.MinimumSkillRequired)
            textColor = Color.AnsiWhiteBright;

        string rawText = $" {skillIdentity.GetSymbolString()} [c:r f:{textColor.GetColorString()}][{child.MinimumSkillRequired}] {abilityIdentity.Name}[c:u]";
        rawText = $"{StringAlignment.Left(rawText, Width - 2)}";
        return StringParsing.Parse(rawText);
    }
}