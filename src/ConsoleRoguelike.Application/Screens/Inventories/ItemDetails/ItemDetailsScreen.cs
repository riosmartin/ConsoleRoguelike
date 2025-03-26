using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class ItemDetailsScreen : MarginContainer
{
    private readonly List<SingleItemDetailsWriter> _singleItemWriters;
    private readonly List<MultipleItemDetailsWriter> _multipleItemWriters;
    private readonly ControlHost _controls;

    private int _currentRow;

    public ItemDetailsScreen(List<SingleItemDetailsWriter> singleItemWriters, List<MultipleItemDetailsWriter> multipleItemWriters, int width = 49, int height = 41) : base("DETAILS", new ScreenSurface(width, height))
    {
        _singleItemWriters = singleItemWriters;
        _multipleItemWriters = multipleItemWriters;

        _controls = new();
        ContainedScreen.SadComponents.Add(_controls);

        ContainedScreen.UseMouse = false;
        UseMouse = false;
    }


    private void ClearDetails()
    {
        _controls.Clear();
        _currentRow = 1;
    }

    private void PrintNullSelection()
    {
        ListDetailsWriterUtils.CreateDefaultLabel($"No Item selected", new Point(1, 1), Color.AnsiWhite, _controls);
    }

    private void PrintMultipleItems(List<ItemStack> itemStacks)
    {
        foreach (MultipleItemDetailsWriter writer in _multipleItemWriters)
        {
            writer.Write(itemStacks, ref _currentRow, _controls);
        }
    }

    private void PrintSingleItem(Item item)
    {
        foreach (SingleItemDetailsWriter writer in _singleItemWriters)
        {
            writer.Write(item, ref _currentRow, _controls);
        }
    }

    public void UpdateView(List<ItemStack> itemStacks)
    {
        ClearDetails();

        if (itemStacks.Count == 0)
            PrintNullSelection();
        else if (itemStacks.Count > 1 || itemStacks[0].Count() > 1)
            PrintMultipleItems(itemStacks);
        else
            PrintSingleItem(itemStacks.First().First());
    }
}