using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Trading;
using ConsoleRoguelike.GameRules.Characters.Creation;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Creation;

internal class StarterEquipment : ScreenObject
{
    private readonly CharacterDraft _draft;
    private readonly ListScreen<ItemStack, Item> _list;
    private readonly ListDetailsScreen<ItemStack, Item> _details;
    private readonly TradeModeScreen _mode;
    private Dictionary<Guid, StarterOffer> _offers;
    private List<StarterOffer> _selection = new();
    private int _quantity;

    public bool Buying { get; private set; } = true;
    public int Quantity => _quantity;
    public int Available => _selection.Count;
    public int Total => _selection.Take(_quantity).Sum(x => x.Price);
    public event Action ModeChanged;

    public StarterEquipment(CharacterDraft draft, int height)
    {
        _draft = draft;
        _list = new ListScreen<ItemStack, Item>(GameTexts.Instance.Get("creation-buy-title"), 98, height,
            new() { new InventoryItemNameColumn(60, draft.Hero), new ConditionColumn(10), new QualityColumn(10), new ValueColumn(10) },
            new ListOptions(false, false));
        _mode = new TradeModeScreen(Buying, "T");
        _mode.OnSwitchSignal += ToggleMode;
        _details = new ListDetailsScreen<ItemStack, Item>(49, height - _mode.Height,
            new(),
            new() { new CommonItemPropertiesWriter(), new EquipmentItemDetailsWriter(), new MeleeItemDetailsWriter(), new RangedItemDetailsWriter(), new UsableItemDetailsWriter(), new ArmorItemDetailsWriter() },
            null, null, draft.Hero, null);
        _details.Position = new Point(_list.Width + 1, 0);
        _mode.Position = new Point(_details.Position.X, _details.Height);
        Children.Add(_details);
        Children.Add(_list);
        Children.Add(_mode);
        _list.OnSelectedRowsUpdated += Select;
        Reload();
    }

    public void ToggleMode()
    {
        Buying = !Buying;
        _mode.SetBuying(Buying);
        _list.SetTitle(GameTexts.Instance.Get(Buying ? "creation-buy-title" : "creation-sell-title"));
        Reload();
        ModeChanged?.Invoke();
    }

    public void MoveSelection(int delta) => _list.MoveSelection(delta);
    public void ExpandSelection() => _list.ExpandOrCollapseSelection();

    public void ChangeQuantity(int delta)
    {
        if (_selection.Count > 0)
            _quantity = Math.Clamp(_quantity + delta, 1, _selection.Count);
    }

    public string Trade()
    {
        if (_quantity == 0)
            return GameTexts.Instance.Get("creation-no-item");
        if (!_draft.TryTrade(_selection.Take(_quantity).Select(x => x.Id), Buying))
            return GameTexts.Instance.Get("creation-not-enough-gold");

        Reload(keepSelection: true);
        return null;
    }

    private void Reload(bool keepSelection = false)
    {
        int selectedRow = keepSelection ? _list.SelectedRowIndex : -1;
        var expanded = keepSelection
            ? _list.ExpandedParents.Select(stack => GetOfferGroup(_offers[stack.First().Id])).ToHashSet()
            : null;
        _offers = (Buying ? _draft.InStock : _draft.Purchased).ToDictionary(x => x.Item.Id);
        var groups = _offers.Values.GroupBy(GetOfferGroup);
        List<ItemStack> stacks = new();
        foreach (var group in groups)
        {
            ItemStack stack = new ItemStack(group.First().Item);
            foreach (StarterOffer offer in group.Skip(1))
                stack.AddItem(offer.Item);
            stacks.Add(stack);
        }
        _list.SetData(stacks, expanded is null ? null : stack => expanded.Contains(GetOfferGroup(_offers[stack.First().Id])));
        if (selectedRow >= 0 && stacks.Count > 0)
            _list.SelectVisibleRow(selectedRow);
        else
            _list.RefreshSelection();
    }

    private static (Type ItemType, Type EnchantmentType, int Price) GetOfferGroup(StarterOffer offer)
    {
        return (offer.Item.GetType(), offer.Item.Enchantment?.GetType(), offer.Price);
    }

    private void Select(List<ItemStack> stacks, List<Item> items)
    {
        if (stacks.Count == 1)
        {
            ItemStack stack = stacks[0];
            _selection = stack.Children.Select(x => _offers[x.Id]).ToList();
            _details.PrintChild(stack.First());
        }
        else if (items.Count == 1)
        {
            _selection = new() { _offers[items[0].Id] };
            _details.PrintChild(items[0]);
        }
        else
        {
            _selection.Clear();
            _details.PrintNullSelection();
        }
        _quantity = _selection.Count == 0 ? 0 : 1;
    }
}
