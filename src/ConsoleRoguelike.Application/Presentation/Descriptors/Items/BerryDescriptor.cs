using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class BerryDescriptor : Descriptor<Item>
{
    public BerryDescriptor(string template) : base(template)
    {

    }

    public override string GetDescription(Character character, Item element)
    {
        if (element is not BaseBerry berry)
            throw new InvalidDescriptorElementException<Item>(typeof(BaseBerry));

        CharacterResourceIdentity resourceIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(berry.ManaType);
        CharacterResourceIdentity foodIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(GameRules.Characters.CharacterResource.Food);
        string manaSymbol = resourceIdentity.GetColoredSymbolString();
        string foodSymbol = foodIdentity.GetColoredSymbolString();
        return $"Restores {element.GetAdjustedValue(BaseBerry.BaseManaRestoration)}{manaSymbol} & {element.GetAdjustedValue(BaseBerry.BaseFoodRestoration)}{foodSymbol}";
    }
}