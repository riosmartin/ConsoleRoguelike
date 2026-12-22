using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists;

/// <summary>
/// A list of items grouped by type. With keepView, filling it again keeps expanded what was expanded and selected what is still there.
/// </summary>
public abstract class ItemListScreen : ListScreen<ItemStack, Item>
{
    private List<Item> _items = new();

    protected ItemListScreen(string title, int width, int height, List<ListColumn<ItemStack, Item>> columns, ListFooter<ItemStack> footer)
        : base(title, width, height, columns, new ListOptions(true, false), footer)
    {
    }

    public void SetItems(List<Item> items, bool keepView = false)
    {
        if (keepView && _items.SequenceEqual(items))
        {
            RefreshSelection();
            return;
        }

        HashSet<Type> expanded = keepView ? ExpandedParents.Select(stack => stack.BaseItemType).ToHashSet() : new();
        HashSet<Guid> selected = new();
        if (keepView)
        {
            foreach (int index in GetSelectedRowIndexes())
            {
                if (_rows[index] is ChildRow<Item> child)
                    selected.Add(child.GetElement().Id);
                else if (_rows[index] is ParentRow<ItemStack, Item> parent)
                    selected.UnionWith(parent.GetElement().Children.Select(item => item.Id));
            }
        }

        //Copied, because a pile gives its own list, which would never differ from itself.
        _items = new List<Item>(items);
        List<ItemStack> stacks = new();
        foreach (var group in items.GroupBy(item => (item.GetType(), (item as ConsoleRoguelike.GameRules.Combat.ReloadableWeapon)?.IsLoaded)))
        {
            ItemStack stack = new ItemStack(group.First());
            foreach (Item item in group.Skip(1))
                stack.AddItem(item);
            stacks.Add(stack);
        }

        SetData(stacks, stack => expanded.Contains(stack.BaseItemType), notifySelectionCleared: !keepView);
        for (int index = 0; index < _rows.Count; index++)
        {
            if (_rows[index] is ChildRow<Item> child && selected.Contains(child.GetElement().Id))
                SelectRow(index);
            else if (_rows[index] is ParentRow<ItemStack, Item> parent && parent.GetElement().Children.All(item => selected.Contains(item.Id)))
                SelectRow(index);
        }

        RefreshSelection();
    }
}
