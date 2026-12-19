using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Screens.Skills;

public class SkillAbilityNameColumn : ListColumn<SkillWithAbilities, SkillUnlock>
{
    private readonly PlayerCharacter _character;
    public int Width { get; }

    public SkillAbilityNameColumn(int width, PlayerCharacter character)
    {
        Width = width;
        _character = character;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center(GameTexts.Instance.Get("ui-column-skills"), Width));
    }

    public ColoredString GetParentContent(SkillWithAbilities parent)
    {
        SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(parent.Skill);
        string rawText = $" {skillIdentity.GetSymbolString()} [{_character.GetSkill(parent.Skill)}] {skillIdentity.Name}";
        rawText = $"{StringAlignment.Left(rawText, Width)}";
        return StringParsing.Parse(rawText);
    }

    public ColoredString GetChildContent(SkillUnlock child)
    {
        SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(child.Skill);
        Color textColor = child.IsAvailable(_character) ? Color.White : Color.Gray;
        string rawText = $" {skillIdentity.GetSymbolString()} [c:r f:{textColor.GetColorString()}][{child.RequiredLevel}] {child.Name} ({child.Kind})[c:u]";
        return StringParsing.Parse(StringAlignment.Left(rawText, Width - 2));
    }
}