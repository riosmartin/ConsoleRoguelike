using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class RottingFeastAbilityCastDescriptor : Descriptor<Ability>
{
    public override string GetDescription(Character character, Ability element)
    {
        if (element is not RottingFeastAbility rottingFeastAbility)
            throw new InvalidDescriptorElementException<RottingFeastAbilityCastDescriptor>(typeof(RottingFeastAbility));

        CharacterResourceIdentity hpIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.Hp);

        return $"Restore {rottingFeastAbility.GetMinHealing(character)}{hpIdentity.GetColoredSymbolString()} to {rottingFeastAbility.GetMaxHealing(character)}{hpIdentity.GetColoredSymbolString()} (depending on item condition & quality)";
    }
}