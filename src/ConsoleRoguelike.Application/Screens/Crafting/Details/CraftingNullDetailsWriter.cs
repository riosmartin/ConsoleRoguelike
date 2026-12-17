using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Crafting.Details;

public class CraftingNullDetailsWriter : NullDetailsWriter
{
    private readonly CraftingListScreen _craftingListScreen;
    private readonly CraftingOptionsWriter _optionsWriter;

    public CraftingNullDetailsWriter(CraftingListScreen craftingListScreen, CraftingOptionsWriter optionsWriter)
    {
        _craftingListScreen = craftingListScreen ?? throw new ArgumentNullException(nameof(craftingListScreen));
        _optionsWriter = optionsWriter ?? throw new ArgumentNullException(nameof(optionsWriter));
    }

    public void Write(ref int row, ControlHost controls)
    {
        string text = _craftingListScreen.IsEmpty ? GameTexts.Instance.Get("ui-crafting-empty") : GameTexts.Instance.Get("ui-crafting-nothing-selected");
        ListDetailsWriterUtils.CreateDefaultLabel(text, new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
        row++;
        _optionsWriter.Write(ref row, controls);
    }
}
