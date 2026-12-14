using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Application.Screens.Skills;

public class SkillsListFooter : ListFooter<SkillWithAbilities>
{
    private readonly Character _character;
    public SkillsListFooter(Character character)
    {
        _character = character ?? throw new ArgumentNullException(nameof(character));
    }

    public void Draw(ScreenSurface contents, List<SkillWithAbilities> data)
    {
        int totalSkillLevel = 0;
        foreach (CharacterSkill skill in Enum.GetValues(typeof(CharacterSkill)))
        {
            totalSkillLevel += _character.GetSkill(skill);
        }
        
        ColoredString footerText = StringParsing.Parse(GameTexts.Instance.Get("ui-skills-footer", ("level", totalSkillLevel)));
        contents.Print(contents.Width / 2 - footerText.Length / 2, contents.Height - 1, footerText);
    }
}