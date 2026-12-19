using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class ManaPotionDescriptor : Descriptor
{
    public ManaPotionDescriptor(string templateKey) : base(templateKey, typeof(BaseManaPotion))
    {

    }

    protected override (string Name, object Value)[] GetArguments(Character character, object element)
    {
        BaseManaPotion manaPotion = (BaseManaPotion)element;

        string manaSymbols = "";
        foreach (CharacterResource manaType in manaPotion.ManaTypes)
        {
            CharacterResourceIdentity manaIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(manaType);
            manaSymbols += StringParsing.SetColor(manaIdentity.Color, $"{manaIdentity.Symbol}");
        }

        return new (string, object)[] { ("manaRestoration", manaPotion.GetRestoration(character, BaseManaPotion.BaseRestoration)), ("manaSymbols", manaSymbols) };
    }
}
