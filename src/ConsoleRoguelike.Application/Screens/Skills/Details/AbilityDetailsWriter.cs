using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Skills.Details;

public class AbilityDetailsWriter : ElementDetailsWriter<CharacterAbility>
{
    public void Write(CharacterAbility element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(element.ParentSkill);
        AbilityIdentity abilityIdentity = GameIdentities.Instance.AbilityIdentityProvider.Get(element);
        
        ListDetailsWriterUtils.CreateDefaultLabel($"{skillIdentity.Symbol} {abilityIdentity.Name} {skillIdentity.Symbol}", new Point(1, row++), skillIdentity.BrightColor, controls);
        row++;

        List<string> descriptionRows = StringSplit.SplitElegantly(abilityIdentity.Description, 40);
        foreach (string descriptionRow in descriptionRows)
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"{descriptionRow}", new Point(1, row++), Color.AnsiWhite, controls);
        }
        row++;

        

        if (element is ActiveAbility activeAbility)
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"[Cast]", new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
            row++;
            ColoredString costMessage = ListDetailsWriterUtils.CreateResourceCostString(activeAbility.AbilityCosts);
            screenSurface.Print(screenSurface.Width / 2 - costMessage.Length / 2, row++, costMessage);
        }

        row++;
        List<string> useDescriptionRows = StringSplit.SplitElegantly(abilityIdentity.CastDescriptor.GetDescription(context.Character, element), 40);
        foreach (string descriptionRow in useDescriptionRows)
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"{descriptionRow}", new Point(1, row++), Color.AnsiWhite, controls);
        }

        row++;
    }
}