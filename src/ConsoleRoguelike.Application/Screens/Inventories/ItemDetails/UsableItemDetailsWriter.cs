using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Resources;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class UsableItemDetailsWriter : ElementDetailsWriter<Item>
{

    public void Write(Item item, ref int row, ControlHost controls)
    {
        Dictionary<CharacterResource, int> useCost = new Dictionary<CharacterResource, int>();
        
        if (item is UsableOnSelfItem usableOnSelfItem)
            useCost = new Dictionary<CharacterResource, int>(usableOnSelfItem.UseCost);
        else if (item is UsableOnTileItem usableOnTileItem)
            useCost = new Dictionary<CharacterResource, int>(usableOnTileItem.UseCost);

        if (!useCost.Any())
            return;

        ListDetailsWriterUtils.CreateDefaultLabel($"[Use Cost]", new Point(1, row++), Color.AnsiWhite, controls);
        row++;

        foreach (KeyValuePair<CharacterResource, int> resourceCost in useCost)
        {
            CharacterResourceIdentity resourceIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(resourceCost.Key);
            ListDetailsWriterUtils.CreateCompoundLabel($"{resourceIdentity.Symbol} ", resourceIdentity.Color, resourceCost.Value.ToString(), Color.AnsiWhite, new Point(1, row++), controls);
        }

        row++;
    }
}