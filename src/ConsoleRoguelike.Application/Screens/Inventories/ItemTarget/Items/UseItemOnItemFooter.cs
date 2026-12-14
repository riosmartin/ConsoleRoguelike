using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemTarget.Items;

public class UseItemOnItemFooter : ListFooter<ItemStack>
{
    private UsableOnItemItem _item;

    public void SetItem(UsableOnItemItem item)
    {
        _item = item;
    }

    public void Draw(ScreenSurface contents, List<ItemStack> data)
    {
        ColoredString footerText = CreateFooterString(data);
        contents.Print(contents.Width / 2 - footerText.Length / 2, contents.Height - 1, footerText);
    }

    private ColoredString CreateFooterString(List<ItemStack> items)
    {
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get((Item)_item);
        string text = GameTexts.Instance.Get("ui-using-footer", ("item", itemIdentity.GetLocalizedName()));

        return StringParsing.Parse($"{text}");
    }
}