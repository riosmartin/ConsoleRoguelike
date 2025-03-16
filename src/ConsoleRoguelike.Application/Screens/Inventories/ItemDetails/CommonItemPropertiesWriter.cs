using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class CommonItemPropertiesWriter : SingleItemDetailsWriter
{
    public void Write(Item item, ref int row, ControlHost controls)
    {

        ItemDetailsWriterUtils.CreateLabel(item.GetType().Name, new Point(1, row++), Color.AnsiWhiteBright, controls);
        row++;
        ItemDetailsWriterUtils.CreateLabel($"Weight: {item.Weight}kg", new Point(1, row++), Color.AnsiWhite, controls);
        ItemDetailsWriterUtils.CreateLabel($"Condition : {item.Condition.CurrentValue}/{item.Condition.MaxValue}", new Point(1, row++), Color.AnsiWhite, controls);
        row++;
        //TODO : Add Base price
    }
}