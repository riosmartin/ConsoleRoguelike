using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Skills.Details;

public class AbilityActionsWriter : ElementDetailsWriter<CharacterAbility>
{
    public void Write(CharacterAbility element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        if (!context.Hero.HasEnoughSkill(element))
        {
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-ability-level-required", ("level", element.MinimumSkillRequired)), new Point(1, row++), Color.AnsiRedBright, controls);
            return;
        } 
        
        if (element is ActiveAbility activeAbility)
        {
            if (!context.Hero.HasEnoughResources(activeAbility.AbilityCosts))
                ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-ability-not-enough-resources"), new Point(1, row++), Color.AnsiRedBright, controls);
            else
            {
                if (activeAbility is SelfTargetAbility)
                    ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-cast-on-self"), new Point(1, row++), ColorExtensions.DetailsActionColor, controls);
                else if (activeAbility is TileTargetAbility)
                    ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-cast-on-tile"), new Point(1, row++), ColorExtensions.DetailsActionColor, controls);
                else if (activeAbility is ItemTargetAbility)
                    ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-cast-on-item"), new Point(1, row++), ColorExtensions.DetailsActionColor, controls);
            }
                
        }
        
        row++;
    }
}