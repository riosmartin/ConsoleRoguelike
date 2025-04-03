using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class UsableItemDetailsWriter : ElementDetailsWriter<Item>
{

    public void Write(Item item, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(item);
        ColoredString useDescription;
        Dictionary<CharacterResource, int> useCosts;

        if (item is UsableOnSelfItem usableOnSelfItem)
        {
            useCosts = new Dictionary<CharacterResource, int>(usableOnSelfItem.UseCost);
            useDescription = itemIdentity.UseOnSelfDescriptor.GetDescription(item);
        }    
        else if (item is UsableOnTileItem usableOnTileItem)
        {
            useCosts = new Dictionary<CharacterResource, int>(usableOnTileItem.UseCost);
            useDescription = itemIdentity.UseOnTileDescriptor.GetDescription(item);
        } 
        else
        {
            return;
        }

        row++;
        ListDetailsWriterUtils.CreateDefaultLabel("[Use]", new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
        row++;
        ColoredString costMessage = ListDetailsWriterUtils.CreateResourceCostString(useCosts);
        screenSurface.Print(screenSurface.Width / 2 - costMessage.Length / 2, row++, costMessage);
        row++;
        List<ColoredString> descriptionRows = useDescription.SplitElegantly(40);
        foreach (ColoredString descriptionRow in descriptionRows)
        {
            screenSurface.Print(screenSurface.Width / 2 - descriptionRow.Length / 2, row++, descriptionRow);
        }

        row++;
    }
}