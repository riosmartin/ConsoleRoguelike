using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Application.Screens.Stealing;

public class StealingListScreen : ListScreen<ItemStack, Item>
{
    private readonly StealChanceColumn _stealChanceColumn;
    public StealingListScreen(int width,
                              int height,
                              PlayerCharacter hero) : base(GameTexts.Instance.Get("ui-steal-title"), width, height, CreateColumns(hero), new ListOptions(true, false), CreateFooter(hero))
    {
        _stealChanceColumn = (StealChanceColumn)_columns.First(x => x is StealChanceColumn);
    }

    private static List<ListColumn<ItemStack, Item>> CreateColumns(PlayerCharacter hero)
    {
        return new List<ListColumn<ItemStack, Item>>()
        {
            new InventoryItemNameColumn(42, hero),
            new WeightColumn(10),
            new ConditionColumn(10),
            new QualityColumn(10),
            new ValueColumn(10),
            new StealChanceColumn(10)
        };
    }

    private static ListFooter<ItemStack> CreateFooter(PlayerCharacter hero)
    {
        //TODO : Create Stealing footer informing your Stealing stat and their Detection stat (And maybe a Difficulty level based on those stats ratio?)
        return new StealingFooter();
    }

    public void SetActors(Character stealer, Stealable target)
    {
        _stealChanceColumn.SetActors(stealer, target);
        ((StealingFooter)_footer).SetActors(stealer, target);
        List<ItemStack> itemStacks = CreateItemStacks(target.GetItems());
        SetData(itemStacks);
    }

    private List<ItemStack> CreateItemStacks(List<Item> items)
    {
        List<ItemStack> itemStacks = new List<ItemStack>();
        foreach (Item item in items)
        {
            ItemStack itemStack = itemStacks.SingleOrDefault(x => x.BaseItemType == item.GetType());
            if (itemStack is null)
            {
                itemStack = new ItemStack(item);
                itemStacks.Add(itemStack);
            }
            else
            {
                itemStack.AddItem(item);
            }
        }
        return itemStacks;
    }

}