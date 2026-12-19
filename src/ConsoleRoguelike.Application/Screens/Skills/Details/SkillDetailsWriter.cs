using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters.Skills;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Skills.Details;

public class SkillDetailsWriter : ElementDetailsWriter<SkillWithAbilities>
{
    public void Write(SkillWithAbilities element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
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
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-skill-trained-by"), new Point(1, row++), Color.AnsiWhiteBright, controls);
        row++;
        foreach (string trainedBy in skillIdentity.TrainedBy)
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"{trainedBy}", new Point(1, row++), Color.AnsiWhite, controls);
        }

        row++;
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-skill-level-grants"), new Point(1, row++), Color.AnsiWhiteBright, controls);
        row++;
        foreach (string levelingBenefits in skillIdentity.LevelingBenefits)
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"{levelingBenefits}", new Point(1, row++), Color.AnsiWhite, controls);
        }

        float baseSkill = context.Hero.GetBaseSkill(element.Skill);
        int level = context.Hero.GetSkill(element.Skill);
        int bonus = context.Hero.GetBonusSkill(element.Skill);
        row++;
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-skill-base-level", ("level", (int)baseSkill)), new Point(1, row++), Color.AnsiWhite, controls);
        string levelText = bonus == 0 ? GameTexts.Instance.Get("ui-skill-level", ("level", level))
                                     : GameTexts.Instance.Get("ui-skill-level-with-bonus", ("level", level), ("bonus", bonus));
        ListDetailsWriterUtils.CreateDefaultLabel(levelText, new Point(1, row++), Color.AnsiWhite, controls);
        int requiredXp = SkillExperience.RequiredXp((int)baseSkill);
        string xpText = requiredXp == 0 ? GameTexts.Instance.Get("ui-skill-mastered")
                                       : GameTexts.Instance.Get("ui-skill-xp", ("xp", SkillExperience.CurrentXp(baseSkill) * 100 / requiredXp));
        ListDetailsWriterUtils.CreateDefaultLabel(xpText, new Point(1, row++), Color.AnsiWhite, controls);
    }
}
