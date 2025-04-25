using ConsoleRoguelike.Application.EventPresentation;
using ConsoleRoguelike.Application.Screens.Inventories;
using ConsoleRoguelike.Application.Screens.Inventories.ItemTarget.Abilities;
using ConsoleRoguelike.Application.Screens.Inventories.ItemTarget.Items;
using ConsoleRoguelike.Application.Screens.Looting;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Screens.Skills;
using ConsoleRoguelike.Application.Screens.Trading;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trading;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens;

public class RootScreen : ScreenObject
{
    public static readonly Point ScreenSize = new Point(160, 45);
    
    public World World { get; private set; }
    public GameEngine Engine { get; private set; }
    public EventPresentationEngine EventPresentationEngine { get; private set; }
    public MainScreen MainScreen { get; private set; }
    public InventoryScreen InventoryScreen { get; private set; }
    public LootScreen LootScreen { get; private set; }
    public BuyScreen BuyScreen { get; private set; }
    public SellScreen SellScreen { get; private set; }
    public SkillsScreen SkillsScreen { get; private set; }
    public InventoryItemTargetScreen InventoryItemTargetScreen { get; private set; }
    public InventoryAbilityItemTargetScreen InventoryAbilityItemTargetScreen { get; private set; }
    public TopLevelScreen ActiveScreen { get; private set; }

    private List<TopLevelScreen> Screens = new List<TopLevelScreen>();
    public RootScreen(World world)
    {
        UseMouse = true;
        World = world;
        EventPresentationEngine = new EventPresentationEngine(this);
        Engine = new GameEngine(World);

        MainScreen = new MainScreen(World, this);
        MainScreen.Position = new Point(0, 0);

        Engine.OnInvalidActionResult += MainScreen.PresentInvalidActionResult;

        InventoryScreen = new InventoryScreen(World);
        InventoryScreen.Position = new Point(0, 0);
        InventoryScreen.IsVisible = false;
        InventoryScreen.OnCloseSignal += OnInventoryClosing;
        InventoryScreen.OnUseItemOnTileSignal += OnUseItemOnTile;


        LootScreen = new LootScreen(World);
        LootScreen.Position = new Point(0, 0);
        LootScreen.IsVisible = false;
        LootScreen.OnCloseSignal += OnLootScreenClosing;

        BuyScreen = new BuyScreen(World, this);
        BuyScreen.Position = new Point(0, 0);
        BuyScreen.IsVisible = false;
        BuyScreen.OnCloseSignal += OnShopScreenClosing;

        SellScreen = new SellScreen(World, this);
        SellScreen.Position = new Point(0, 0);
        SellScreen.IsVisible = false;
        SellScreen.OnCloseSignal += OnShopScreenClosing;

        SkillsScreen = new SkillsScreen(World);
        SkillsScreen.Position = new Point(0, 0);
        SkillsScreen.IsVisible = false;
        SkillsScreen.OnCloseSignal += OnSkillsScreenClosing;
        SkillsScreen.OnTileTargetAbilityCast += OnTileTargetAbilityCastSelected;
        SkillsScreen.OnSelfTargetAbilityCast += OnSelfTargetAbilityCastSelected;
        SkillsScreen.OnItemTargetAbilityCast += OnItemTargetAbilityCastSelected;
        InventoryItemTargetScreen = new InventoryItemTargetScreen(World);
        InventoryItemTargetScreen.Position = new Point(0, 0);
        InventoryItemTargetScreen.IsVisible = false;
        InventoryItemTargetScreen.OnCloseSignal += OnInventoryItemTargetScreenClosing;
        InventoryItemTargetScreen.OnUseOnItemSignal += OnInventoryItemTargetScreenUsingItem;

        InventoryAbilityItemTargetScreen = new InventoryAbilityItemTargetScreen(World);
        InventoryAbilityItemTargetScreen.Position = new Point(0, 0);
        InventoryAbilityItemTargetScreen.IsVisible = false;
        InventoryAbilityItemTargetScreen.OnCloseSignal += OnInventoryAbilityTargetScreenClosing;
        InventoryAbilityItemTargetScreen.OnCastOnItemSignal += OnInventoryAbilityTargetScreenCasting;

        Screens.Add(MainScreen);
        Screens.Add(InventoryScreen);
        Screens.Add(LootScreen);
        Screens.Add(BuyScreen);
        Screens.Add(SellScreen);
        Screens.Add(SkillsScreen);
        Screens.Add(InventoryItemTargetScreen);
        Screens.Add(InventoryAbilityItemTargetScreen);

        foreach (ScreenSurface screen in Screens)
        {
            Children.Add(screen);
        }

        OpenMainScreen();
    }

    private void CloseAllScreens()
    {
        foreach (ScreenSurface screen in Screens)
        {
            screen.IsVisible = false;
            screen.IsFocused = false;
        }
    }

    private void OnInventoryClosing()
    {
        OpenMainScreen();
    }

    private void OnLootScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnShopScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnSkillsScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnInventoryItemTargetScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnInventoryAbilityTargetScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnTileTargetAbilityCastSelected(TileTargetAbility ability)
    {
        MainScreen.SetState(new TileTargetAbilityState(MainScreen, World, this, ability));
        SetActiveScreen(MainScreen);
    }

    private void OnSelfTargetAbilityCastSelected(SelfTargetAbility ability)
    {
        World.Hero.SetNextAction(new CastSelfTargetAbilityAction(ability));
        SetActiveScreen(MainScreen);
    }

    private void OnItemTargetAbilityCastSelected(ItemTargetAbility ability)
    {
        InventoryAbilityItemTargetScreen.SetOwner(World.Hero, ability);
        SetActiveScreen(InventoryAbilityItemTargetScreen);
    }
    
    private void OnUseItemOnTile(UsableOnTileItem item)
    {
        MainScreen.SetState(new TileTargetItemState(MainScreen, World, this, item));
        SetActiveScreen(MainScreen);
    }

    private void OnInventoryItemTargetScreenUsingItem(Item targetItem, UsableOnItemItem item)
    {
        World.Hero.SetNextAction(new UseItemOnItemAction(item, targetItem));
        SetActiveScreen(MainScreen);
    }

    private void OnInventoryAbilityTargetScreenCasting(Item targetItem, ItemTargetAbility ability)
    {
        World.Hero.SetNextAction(new CastItemTargetAbilityAction(ability, targetItem));
        SetActiveScreen(MainScreen);
    }

    
    public void SetActiveScreen(TopLevelScreen screen)
    {
        CloseAllScreens();
        screen.IsVisible = true;
        screen.IsFocused = true;
        ActiveScreen = screen;
    }

    public void OpenMainScreen()
    {
        SetActiveScreen(MainScreen);
    }

    public void OpenInventory()
    {
        InventoryScreen.SetOwner(World.Hero);
        SetActiveScreen(InventoryScreen);
    }

    public void OpenLootScreen(Point tilePosition)
    {
        LootScreen.SetTilePosition(tilePosition);
        SetActiveScreen(LootScreen);
    }

    public void OpenBuyScreen(Trader seller)
    {
        BuyScreen.SetSeller(seller);
        SetActiveScreen(BuyScreen);
    }

    public void OpenSellScreen(Trader buyer)
    {
        SellScreen.SetBuyer(buyer);
        SetActiveScreen(SellScreen);
    }

    public void OpenSkillsScreen()
    {
        SkillsScreen.SetAbilities(World.Properties.CharacterAbilities);
        SetActiveScreen(SkillsScreen);
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        base.ProcessKeyboard(keyboard);
        return ActiveScreen.ProcessKeyboard(keyboard);
    }
}