using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;

public class InventoryFooter : ListFooter<ItemStack>
{
    private readonly Humanoid _owner;

    public InventoryFooter(Humanoid owner)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    public void Draw(ScreenSurface contents, List<ItemStack> data)
    {
        ColoredString footerText = CreateFooterString(data);
        contents.Print(contents.Width / 2 - footerText.Length / 2, contents.Height - 1, footerText);
    }

    private ColoredString CreateFooterString(List<ItemStack> items)
    {
        float totalWeight = items.Sum(x => x.Weight);
        int itemCount = items.Sum(x => x.Count());

        string text = $"< Carrying {itemCount} Items ({totalWeight}kg) and [c:r f:AnsiYellowBright]${_owner.Gold}[c:u] >";

        return StringParsing.Parse($"{text}");
    }
}