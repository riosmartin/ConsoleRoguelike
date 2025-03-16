using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using SadConsole;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class InventoryItemDetailsScreen : MarginContainer
{
    private readonly Label _itemNameLabel;
    private readonly Label _weightLabel;
    private readonly Label _conditionLabel;
    private readonly Label _meleeTitleLabel;
    private readonly Label _meleeDamageLabel;
    private readonly Label _armorTitleLabel;
    private readonly Label _armorValueLabel;
    private readonly Label _equipmentTitleLabel;
    private readonly Panel _equipmentMutatorsPanel;
    private readonly Panel _actionsPanel;

    private readonly ControlHost _controls;

    public InventoryItemDetailsScreen() : base("DETAILS", new ScreenSurface(50, 41))
    {
        //TODO : Consider replacing MouseMove with MouseClick for selecting items, so you can select something and move the mouse.
        //Add the possible operations to the Item Details? Or create a specific panel for it?

        _controls = new();
        ContainedScreen.SadComponents.Add(_controls);

        ContainedScreen.UseMouse = false;
        UseMouse = false;

        _itemNameLabel = CreateLabel();
        _meleeTitleLabel = CreateLabel();
        _meleeDamageLabel = CreateLabel();
        _armorTitleLabel = CreateLabel();
        _armorValueLabel = CreateLabel();
        _weightLabel = CreateLabel();
        _conditionLabel = CreateLabel();
        _equipmentTitleLabel = CreateLabel();
        _equipmentMutatorsPanel = new Panel(46, 1);
        _equipmentMutatorsPanel.UseMouse = false;
        _actionsPanel = new Panel(46, 1);
        _actionsPanel.UseMouse = false;

        _itemNameLabel.TextColor = Color.AnsiWhiteBright;
        _meleeTitleLabel.TextColor = Color.AnsiWhiteBright;
        _armorTitleLabel.TextColor = Color.AnsiWhiteBright;
        _equipmentTitleLabel.TextColor = Color.AnsiWhiteBright;

        _controls.Add(_itemNameLabel);
        _controls.Add(_weightLabel);
        _controls.Add(_conditionLabel);
        _controls.Add(_meleeTitleLabel);
        _controls.Add(_meleeDamageLabel);
        _controls.Add(_armorTitleLabel);
        _controls.Add(_armorValueLabel);
        _controls.Add(_equipmentTitleLabel);
        _controls.Add(_equipmentMutatorsPanel);
        _controls.Add(_actionsPanel);

        UpdateView(new List<ItemStack>());
    }

    private Label CreateLabel()
    {
        Label label = new Label(46);
        label.Alignment = HorizontalAlignment.Center;
        label.FocusOnMouseClick = false;
        return label;
    }

    public void ClearControls()
    {
        foreach (Label label in _controls.Where(x => x is Label).Cast<Label>())
        {
            label.IsVisible = false;
        }
        _equipmentMutatorsPanel.Clear();
        _equipmentMutatorsPanel.IsVisible = false;
    }

    public void UpdateView(List<ItemStack> itemStacks)
    {
        ClearControls();

        if (itemStacks.Count == 0)
        {
            _itemNameLabel.IsVisible = true;
            _itemNameLabel.Position = new Point(1, 1);
            _itemNameLabel.DisplayText = $"No Item selected";
            return;
        }


        if (itemStacks.Count > 1 || itemStacks[0].Count() > 1)
        {
            _itemNameLabel.IsVisible = true;
            _itemNameLabel.Position = new Point(1, 1);
            int itemCount = 0;
            foreach(ItemStack itemStack in itemStacks)
            {
                itemCount += itemStack.Count();
            }
            _itemNameLabel.DisplayText = $"{itemCount} Items selected";
            return;
        }

        Item item = itemStacks.First().First();
        int currentRow = 1;
        _itemNameLabel.IsVisible = true;
        _itemNameLabel.Position = new Point(1, currentRow++);
        _itemNameLabel.DisplayText = item.GetType().Name;

        currentRow++;

        _weightLabel.IsVisible = true;
        _weightLabel.Position = new Point(1, currentRow++);
        _weightLabel.DisplayText = $"Weight: {item.Weight}kg";

        _conditionLabel.IsVisible = true;
        _conditionLabel.Position = new Point(1, currentRow++);
        _conditionLabel.DisplayText = $"Condition : {item.Condition.CurrentValue}/{item.Condition.MaxValue}";

        if (item is Equipment equippable)
            DisplayEquippableProperties(equippable, ref currentRow);

        if (item is MeleeWeapon meleeWeapon)
            DisplayMeleeWeaponProperties(meleeWeapon, ref currentRow);

        if (item is Armor armor)
            DisplayArmorProperties(armor, ref currentRow);



        

    }

    private void DisplayMeleeWeaponProperties(MeleeWeapon meleeWeapon, ref int currentRow)
    {
        _meleeTitleLabel.IsVisible = true;
        _meleeDamageLabel.IsVisible = true;
        currentRow++;

        _meleeTitleLabel.Position = new Point(1, currentRow++);
        currentRow++;
        _meleeDamageLabel.Position = new Point(1, currentRow++);

        _meleeTitleLabel.DisplayText = "[Melee]";
        _meleeDamageLabel.DisplayText = $"Damage: {meleeWeapon.MeleeDamage}";

        currentRow++;
    }

    private void DisplayArmorProperties(Armor armor, ref int currentRow)
    {
        _armorTitleLabel.IsVisible = true;
        _armorValueLabel.IsVisible = true;

        currentRow++;

        _armorTitleLabel.Position = new Point(1, currentRow++);
        currentRow++;
        _armorValueLabel.Position = new Point(1, currentRow++);

        _armorTitleLabel.DisplayText = "[Armor]";
        _armorValueLabel.DisplayText = $"Armor Value: {armor.ArmorValue}";

        currentRow++;
    }

    private void DisplayEquippableProperties(Equipment equipment, ref int currentRow)
    {
        _equipmentTitleLabel.IsVisible = true;
        currentRow++;
        _equipmentTitleLabel.Position = new Point(1, currentRow++);

        string equippableBodyParts = string.Empty;
        foreach (BodyPart bodyPart in equipment.BodyParts)
        {
            if (string.IsNullOrEmpty(equippableBodyParts))
                equippableBodyParts = $"{bodyPart}";
            else
                equippableBodyParts += $", {bodyPart}";
        }

        _equipmentTitleLabel.DisplayText = $"[Can be Equipped on {equippableBodyParts}]";

        if (equipment.Mutators.Count > 0)
        {
            currentRow++;
            _equipmentMutatorsPanel.Position = new Point(1, currentRow++);
            _equipmentMutatorsPanel.IsVisible = true;
            _equipmentMutatorsPanel.Resize(_equipmentMutatorsPanel.Width, equipment.Mutators.Count);

            for (int i = 0; i < equipment.Mutators.Count; i++)
            {
                Label label = CreateLabel();
                label.DisplayText = equipment.Mutators[i].GetString();
                label.Position = new Point(0, i);
                _equipmentMutatorsPanel.Add(label);
            }
            currentRow++;
        }
        
    }

    private void SetAvailableActions(List<string> actions)
    {/*
        if (actions.Count > 0)
        {
            currentRow++;
            _actionsPanel.Position = new Point(1, currentRow++);
            _actionsPanel.IsVisible = true;
            _actionsPanel.Resize(_equipmentMutatorsPanel.Width, equipment.Mutators.Count);

            for (int i = 0; i < equipment.Mutators.Count; i++)
            {
                Label label = CreateLabel();
                label.DisplayText = equipment.Mutators[i].GetString();
                label.Position = new Point(0, i);
                _equipmentMutatorsPanel.Add(label);
            }
            currentRow++;
        }*/

    }
}