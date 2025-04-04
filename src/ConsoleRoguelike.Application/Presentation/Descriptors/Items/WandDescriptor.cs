using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class WandDescriptor : Descriptor<Item>
{
    public override string GetDescription(Character character, Item element)
    {
        if (element is not BaseMagicWand wand)
            throw new InvalidDescriptorElementException<Item>(typeof(BaseMagicWand));

        AbilityIdentity abilityIdentity = GameIdentities.Instance.AbilityIdentityProvider.Get(wand.Ability);
        return abilityIdentity.CastDescriptor.GetDescription(character, wand.Ability);
    }
}