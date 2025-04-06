using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class ManaPotionDescriptor : Descriptor<Item>
{
    private static readonly string RestorationValueToken = "{manaRestoration}";
    private static readonly string ManaSymbolsToken = "{manaSymbols}";
    public ManaPotionDescriptor(string template) : base(template, typeof(BaseManaPotion))
    {

    }

    protected override string BuildDescription(Character character, Item element)
    {
        BaseManaPotion manaPotion = (BaseManaPotion)element;

        string manaSymbols = "";
        foreach (CharacterResource manaType in manaPotion.ManaTypes)
        {
            CharacterResourceIdentity manaIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(manaType);
            manaSymbols += StringParsing.SetColor(manaIdentity.Color, $"{manaIdentity.Symbol}");
        }

        return _template.Replace(RestorationValueToken, $"{element.GetAdjustedValue(BaseManaPotion.BaseRestoration)}")
                        .Replace(ManaSymbolsToken, manaSymbols);
    }
}