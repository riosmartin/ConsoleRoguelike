using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class RottenMatterDescriptor : Descriptor<Item>
{
    public override string GetDescription(Character character, Item element)
    {
        if (element is not RottenMatter)
            throw new InvalidDescriptorElementException<Item>(typeof(RottenMatter));

        CharacterResourceIdentity foodIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.Food);
        string foodSymbol = foodIdentity.GetColoredSymbolString();
        return $"Restores {element.GetAdjustedValue(Apple.BaseFoodValue)}{foodSymbol} & has a high chance of applying a disease";
    }
}