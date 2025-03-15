using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using SadConsole;
using SadConsole.UI;
using SadConsole.UI.Controls;
using System;
using System.Collections.Generic;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class ItemDetailsScreen : MarginContainer
{
    private readonly List<SingleItemDetailsWriter> _singleItemWriters;
    private readonly List<MultipleItemDetailsWriter> _multipleItemWriters;
    private readonly ControlHost _controls;

    private int _currentRow;

    public ItemDetailsScreen(List<SingleItemDetailsWriter> singleItemWriters, List<MultipleItemDetailsWriter> multipleItemWriters) : base("DETAILS", new ScreenSurface(50, 41))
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
        ItemDetailsWriterUtils.CreateLabel($"No Item selected", new Point(1, 1), Color.AnsiWhite, _controls);
    }

    private void PrintMultipleItems(List<ItemStack> itemStacks)
    {
        foreach(MultipleItemDetailsWriter writer in _multipleItemWriters)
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