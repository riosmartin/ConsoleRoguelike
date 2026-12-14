using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Application.Screens.Stealing;

public class StealChanceColumn : ListColumn<ItemStack, Item>
{
    private Character _stealer;
    private Stealable _target;
    public int Width { get; }

    public StealChanceColumn(int width)
    {
        Width = width;
    }

    public void SetActors(Character stealer, Stealable target)
    {
        _stealer = stealer;
        _target = target;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center(GameTexts.Instance.Get("ui-column-steal"), Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        float stealChance = StealItemsAction.GetStealChance(_stealer, _target, parent.Children);
        return StringParsing.Parse($"[c:r f:{ItemPresentationUtils.ColorFromCondition((int)stealChance).GetColorString()}]{StringAlignment.Right($"{ItemPresentationUtils.GetStealChanceString(stealChance)}  ", Width)}[c:u]");
    }

    public ColoredString GetChildContent(Item child)
    {
        
        float stealChance = StealItemsAction.GetItemStealChance(_stealer, _target, child);
        return StringParsing.Parse($"[c:r f:{ItemPresentationUtils.ColorFromCondition((int)stealChance).GetColorString()}]{StringAlignment.Right($"{ItemPresentationUtils.GetStealChanceString(stealChance)}  ", Width)}[c:u]");
    }
}