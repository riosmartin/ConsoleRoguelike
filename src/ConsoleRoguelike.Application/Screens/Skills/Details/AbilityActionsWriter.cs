using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Skills.Details;

public class AbilityActionsWriter : ElementDetailsWriter<SkillUnlock>
{
    public void Write(SkillUnlock unlock, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        CharacterAbility element = unlock.Ability;
        if (element is not ActiveAbility)
            return;
        if (!context.Hero.HasEnoughSkill(element) && !(element is StealthToggleAbility && context.Hero.HasBuff(typeof(ConsoleRoguelike.GameRules.Characters.Buffs.StealthBuff))))
        {
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-ability-level-required", ("level", element.MinimumSkillRequired)), new Point(1, row++), Color.AnsiRedBright, controls);
            return;
        } 
        
        if (element is ActiveAbility activeAbility)
        {
            if (context.World is not null && context.Hero.GetAbilityCooldown(element, context.World.CurrentRound) > 0)
                return;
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