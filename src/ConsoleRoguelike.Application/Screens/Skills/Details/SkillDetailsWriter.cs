using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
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

    public void Write(SkillWithAbilities element, ref int row, ControlHost controls)
    {
        SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(element.Skill);
        ListDetailsWriterUtils.CreateDefaultLabel($"[{skillIdentity.Name}]", new Point(1, row++), skillIdentity.BrightColor, controls);
        row++;
        //TODO : Add description, current lvl, etc
    }
}