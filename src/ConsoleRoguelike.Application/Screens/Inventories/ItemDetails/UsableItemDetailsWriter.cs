using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class UsableItemDetailsWriter : ElementDetailsWriter<Item>
{
    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(element);
        string useDescription;
        Dictionary<CharacterResource, int> useCosts;
        bool consumesTurn;

        if (element is UsableOnSelfItem usableOnSelfItem)
        {
            useCosts = new Dictionary<CharacterResource, int>(usableOnSelfItem.UseCost);
            consumesTurn = usableOnSelfItem.ConsumesTurn;
            useDescription = itemIdentity.UseOnSelfDescriptor.GetDescription(context.Hero, element);
        }    
        else if (element is UsableOnTileItem usableOnTileItem)
        {
            useCosts = new Dictionary<CharacterResource, int>(usableOnTileItem.UseCost);
            consumesTurn = usableOnTileItem.ConsumesTurn;
            useDescription = itemIdentity.UseOnTileDescriptor.GetDescription(context.Hero, element);
        } 
        else
        {
            return;
        }

        row++;
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-use"), new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
        row++;
        ColoredString costMessage = ListDetailsWriterUtils.CreateResourceCostString(useCosts, consumesTurn);
        ListDetailsWriterUtils.CreateDefaultColoredLabel(costMessage, new Point(1, row++), HorizontalAlignment.Center, controls);
        row++;
        List<ColoredString> descriptionRows = StringParsing.Parse(useDescription).SplitElegantly(40);
        foreach (ColoredString descriptionRow in descriptionRows)
        {
            ListDetailsWriterUtils.CreateDefaultColoredLabel(descriptionRow, new Point(1, row++), HorizontalAlignment.Center, controls);
        }

        row++;
    }
}