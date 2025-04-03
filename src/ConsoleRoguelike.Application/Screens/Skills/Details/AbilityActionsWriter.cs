using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Skills.Details;

public class AbilityActionsWriter : ElementDetailsWriter<CharacterAbility>
{
    private readonly Character _character;

    public AbilityActionsWriter(Character character)
    {
        _character = character ?? throw new ArgumentNullException(nameof(character));
    }

    public void Write(CharacterAbility element, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        if (!_character.HasEnoughSkill(element))
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"Skill level {element.MinimumSkillRequired} required", new Point(1, row++), Color.AnsiRedBright, controls);
            return;
        } 
        
        if (element is ActiveAbility activeAbility )
        {
            if (!_character.HasEnoughResources(activeAbility.AbilityCosts))
                ListDetailsWriterUtils.CreateDefaultLabel($"Not enough resources to cast", new Point(1, row++), Color.AnsiRedBright, controls);
            else
                ListDetailsWriterUtils.CreateDefaultLabel($"[F] Use ability", new Point(1, row++), ColorExtensions.DetailsActionColor, controls);
        }
        
        row++;
    }
}