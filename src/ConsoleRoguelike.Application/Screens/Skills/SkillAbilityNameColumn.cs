using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Shared;
using SadConsole.Effects;
using SadConsole.StringParser;
using SadConsole.StringParser.BBCode;
using System.Xml.Linq;

namespace ConsoleRoguelike.Application.Screens.Skills;

public class SkillAbilityNameColumn : ListColumn<SkillWithAbilities, CharacterAbility>
{
    private readonly IParser _parser;
    private readonly Character _character;
    public int Width { get; }

    public SkillAbilityNameColumn(int width, Character character)
    {
        Width = width;
        _parser = new Default();
        _character = character;
    }

    public ColoredString GetHeader()
    {
        return _parser.Parse(StringAlignment.Center("Skills & Abilities", Width));
    }

    public ColoredString GetParentContent(SkillWithAbilities parent)
    {
        SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(parent.Skill);
        string rawText = $"[{_character.GetSkill(parent.Skill)}/100] {parent.Skill}";
        rawText = $"{StringAlignment.Left(rawText, Width)}";
        rawText = $"[c:r f:{skillIdentity.BrightColor.GetColorString()}]{rawText}[c:u]";
        return _parser.Parse(rawText);
    }

    public ColoredString GetChildContent(CharacterAbility child)
    {
        SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(child.ParentSkill);
        Color color = skillIdentity.BrightColor;
        if (_character.GetSkill(child.ParentSkill) < child.MinimumSkillRequired)
            color = skillIdentity.DarkColor;

        string rawText = $"[{child.MinimumSkillRequired}] {child.GetType().Name}";
        rawText = $"{StringAlignment.Left(rawText, Width - 2)}";
        rawText = $"[c:r f:{color.GetColorString()}]{rawText}[c:u]";
        return _parser.Parse(rawText);
    }
}