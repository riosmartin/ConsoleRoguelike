using ConsoleRoguelike.Application.Presentation.Identities.Character.Resources;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Identities.Descriptors;

public class FoodDescriptor : Descriptor<Item>
{
    public override ColoredString GetDescription(Item element)
    {
        if (element is not Apple apple)
            throw new InvalidDescriptorElementException<Item>(typeof(Apple));

        CharacterResourceIdentity foodIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.Food);
        string foodSymbol = foodIdentity.GetColoredSymbolString();
        string baseString = $"Restores {element.GetAdjustedValue(Apple.BaseFoodValue)} {foodSymbol}";
        return _parser.Parse(baseString);
    }
}