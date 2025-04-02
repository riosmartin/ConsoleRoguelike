using ConsoleRoguelike.Application.Presentation.Identities.Character.Resources;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Identities.Descriptors;

public class BerryDescriptor : Descriptor<Item>
{
    public override ColoredString GetDescription(Item element)
    {
        if (element is not BaseBerry berry)
            throw new InvalidDescriptorElementException<Item>(typeof(BaseBerry));

        CharacterResourceIdentity resourceIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(berry.ManaType);
        CharacterResourceIdentity foodIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(GameRules.Characters.CharacterResource.Food);
        string manaSymbol = resourceIdentity.GetColoredSymbolString();
        string foodSymbol = foodIdentity.GetColoredSymbolString();
        string baseString = $"Restores {element.GetAdjustedValue(BaseBerry.BaseManaRestoration)} {manaSymbol} & {element.GetAdjustedValue(BaseBerry.BaseFoodRestoration)} {foodSymbol}";
        return _parser.Parse(baseString);
    }
}