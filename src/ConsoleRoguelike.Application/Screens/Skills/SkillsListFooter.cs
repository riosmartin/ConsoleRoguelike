using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Skills;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Skills;

public class SkillsListFooter : ListFooter<SkillWithAbilities>
{
    private readonly Character _character;
    private readonly IParser _parser;
    public SkillsListFooter(Character character)
    {
        _character = character ?? throw new ArgumentNullException(nameof(character));
        _parser = new Default();
    }

    public void Draw(ScreenSurface contents, List<SkillWithAbilities> data)
    {
        int totalSkillLevel = 0;
        foreach (CharacterSkill skill in Enum.GetValues(typeof(CharacterSkill)))
        {
            totalSkillLevel += _character.GetSkill(skill);
        }
        
        ColoredString footerText = _parser.Parse($"Total Skill lvl : {totalSkillLevel}");
        contents.Print(contents.Width / 2 - footerText.Length / 2, contents.Height - 1, footerText);
    }
}