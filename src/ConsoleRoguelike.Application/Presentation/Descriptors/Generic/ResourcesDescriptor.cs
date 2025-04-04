using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Generic;

public static class ResourcesDescriptor
{
    public static ColoredString CreateResourceCostString(Dictionary<CharacterResource, int> useCost)
    {
        //TODO : Replace with identity string
        string payTitle = "Pay ";
        ColoredString costMessage = new ColoredString(payTitle, Color.AnsiWhite, Color.Transparent);
        foreach (KeyValuePair<CharacterResource, int> resourceCost in useCost)
        {
            CharacterResourceIdentity resourceIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(resourceCost.Key);
            ColoredString symbolColoredString = new ColoredString(new ColoredGlyphAndEffect
            {
                Glyph = resourceIdentity.Symbol,
                Foreground = resourceIdentity.Color,
                Background = Color.Transparent
            });

            if (costMessage.Length > payTitle.Length)
                costMessage += new ColoredString("+", Color.AnsiWhiteBright, Color.Transparent);

            costMessage += new ColoredString($"{resourceCost.Value}", Color.AnsiWhite, Color.Transparent) + symbolColoredString;
        }

        return costMessage;
    }
}