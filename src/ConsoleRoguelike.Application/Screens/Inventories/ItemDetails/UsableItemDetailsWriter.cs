using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class UsableItemDetailsWriter : ElementDetailsWriter<Item>
{

    public void Write(Item item, ref int row, ControlHost controls)
    {
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(item);
        ColoredString useDescription;
        Dictionary<CharacterResource, int> useCost;
        string useTitle;

        if (item is UsableOnSelfItem usableOnSelfItem)
        {
            useCost = new Dictionary<CharacterResource, int>(usableOnSelfItem.UseCost);
            useTitle = "[Use on Self]";
            useDescription = itemIdentity.UseOnSelfDescriptor.GetDescription(item);
        }    
        else if (item is UsableOnTileItem usableOnTileItem)
        {
            useCost = new Dictionary<CharacterResource, int>(usableOnTileItem.UseCost);
            useTitle = "[Use on Tile]";
            useDescription = itemIdentity.UseOnTileDescriptor.GetDescription(item);
        } 
        else
        {
            return;
        }

        ListDetailsWriterUtils.CreateDefaultLabel(useTitle, new Point(1, row++), Color.AnsiWhite, controls);
        row++;

        foreach (KeyValuePair<CharacterResource, int> resourceCost in useCost)
        {
            CharacterResourceIdentity resourceIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(resourceCost.Key);
            ListDetailsWriterUtils.CreateCompoundLabel($"{resourceIdentity.Symbol} ", resourceIdentity.Color, resourceCost.Value.ToString(), Color.AnsiWhite, new Point(1, row++), controls);
        }

        row++;

        this.

        ListDetailsWriterUtils.CreateDefaultLabel($"[Use on Self]", new Point(1, row++), Color.AnsiWhite, controls);
    }
}