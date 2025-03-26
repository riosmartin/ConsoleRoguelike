using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Skills;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Skills.Details;

public class AbilityDetailsWriter : ElementDetailsWriter<CharacterAbility>
{
    private readonly Character _character;

    public AbilityDetailsWriter(Character character)
    {
        _character = character ?? throw new ArgumentNullException(nameof(character));
    }

    public void Write(CharacterAbility element, ref int row, ControlHost controls)
    {
        SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(element.ParentSkill);
        Color color = skillIdentity.BrightColor;
        
        ListDetailsWriterUtils.CreateDefaultLabel($"[{element.GetType().Name}]", new Point(1, row++), color, controls);
        row++;
    }
}