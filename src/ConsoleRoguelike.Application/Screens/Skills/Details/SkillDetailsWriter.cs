using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Skills;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Skills.Details;

public class SkillDetailsWriter : ElementDetailsWriter<SkillWithAbilities>
{
    private readonly Character _character;

    public SkillDetailsWriter(Character character)
    {
        _character = character ?? throw new ArgumentNullException(nameof(character));
    }

    public void Write(SkillWithAbilities element, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(element.Skill);
        ListDetailsWriterUtils.CreateDefaultLabel($"{skillIdentity.Symbol} {skillIdentity.Name} {skillIdentity.Symbol}", new Point(1, row++), skillIdentity.BrightColor, controls);
        row++;
        List<string> descriptionRows = StringSplit.SplitElegantly(skillIdentity.Description, 40);
        foreach(string descriptionRow in descriptionRows)
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"{descriptionRow}", new Point(1, row++), Color.AnsiWhite, controls);
        }
        
        row++;
        ListDetailsWriterUtils.CreateDefaultLabel($"[Trained By]", new Point(1, row++), Color.AnsiWhiteBright, controls);
        row++;
        foreach (string trainedBy in skillIdentity.TrainedBy)
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"{trainedBy}", new Point(1, row++), Color.AnsiWhite, controls);
        }

        row++;
        ListDetailsWriterUtils.CreateDefaultLabel($"[Each level grants]", new Point(1, row++), Color.AnsiWhiteBright, controls);
        row++;
        foreach (string levelingBenefits in skillIdentity.LevelingBenefits)
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"{levelingBenefits}", new Point(1, row++), Color.AnsiWhite, controls);
        }

        row++;
        ListDetailsWriterUtils.CreateDefaultLabel($"Current level [{_character.GetSkill(element.Skill)}/100]", new Point(1, row++), Color.AnsiWhite, controls);
        ListDetailsWriterUtils.CreateDefaultLabel($"Current XP [{_character.GetSkillXp(element.Skill)}/100]", new Point(1, row++), Color.AnsiWhite, controls);
    }
}