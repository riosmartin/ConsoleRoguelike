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
        if (!context.Character.HasEnoughSkill(element))
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"Skill level {element.MinimumSkillRequired} required", new Point(1, row++), Color.AnsiRedBright, controls);
            return;
        } 
        
        if (element is ActiveAbility activeAbility)
        {
            if (!context.Character.HasEnoughResources(activeAbility.AbilityCosts))
                ListDetailsWriterUtils.CreateDefaultLabel($"Not enough resources to cast", new Point(1, row++), Color.AnsiRedBright, controls);
            else
            {
                if (activeAbility is SelfTargetAbility)
                    ListDetailsWriterUtils.CreateDefaultLabel($"[F] Cast on self", new Point(1, row++), ColorExtensions.DetailsActionColor, controls);
                else if (activeAbility is TileTargetAbility)
                    ListDetailsWriterUtils.CreateDefaultLabel($"[F] Cast on tile", new Point(1, row++), ColorExtensions.DetailsActionColor, controls);
                else if (activeAbility is ItemTargetAbility)
                    ListDetailsWriterUtils.CreateDefaultLabel($"[F] Cast on item", new Point(1, row++), ColorExtensions.DetailsActionColor, controls);
            }
                
        }
        
        row++;
    }
}