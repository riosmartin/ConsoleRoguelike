using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;

public class InventoryFooter : ListFooter<ItemStack, Item>
{
    private readonly Humanoid _owner;

    public InventoryFooter(Humanoid owner)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    public void Draw(ScreenSurface contents, ListData<ItemStack, Item> data)
    {
        ColoredString footerText = CreateFooterString(data);
        contents.Print(contents.Width / 2 - footerText.Length / 2, contents.Height - 1, footerText);
    }

    private ColoredString CreateFooterString(ListData<ItemStack, Item> items)
    {
        float totalWeight = items.Sum(x => x.Item1.Weight);
        int itemCount = items.Sum(x => x.Item1.Count());

        string text = $"< {itemCount} Items ({totalWeight}kg) - Carrying [c:r f:AnsiYellowBright]${_owner.Gold}[c:u] >";

        IParser parser = new Default();
        return parser.Parse($"{text}");
    }
}