using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class ManaPotionDescriptor : Descriptor<Item>
{
    public override string GetDescription(Character character, Item element)
    {
        if (element is not BaseManaPotion manaPotion)
            throw new DescriptorException("Can't use a ManaPotionDescriptor with a non-potion item");

        string manaSymbols = "";
        foreach (CharacterResource manaType in manaPotion.ManaTypes)
        {
            CharacterResourceIdentity manaIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(manaType);
            manaSymbols += StringParsing.SetColor(manaIdentity.Color, $"{manaIdentity.Symbol}");
        }

        return $"Restores {element.GetAdjustedValue(BaseManaPotion.BaseRestoration)}{manaSymbols}";
    }
}