using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class WandDescriptor : Descriptor<Item>
{
    public WandDescriptor(string template) : base(template, typeof(BaseMagicWand))
    {

    }

    protected override string BuildDescription(Character character, Item element)
    {
        BaseMagicWand wand = (BaseMagicWand)element;
        AbilityIdentity abilityIdentity = GameIdentities.Instance.AbilityIdentityProvider.Get(wand.Ability);
        return abilityIdentity.CastDescriptor.GetDescription(character, wand.Ability);
    }
}