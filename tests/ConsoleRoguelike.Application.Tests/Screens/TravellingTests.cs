using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.Demo.Inhabitants.MapBoards;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.GameRules.Engine.Time;

namespace ConsoleRoguelike.Application.Tests.Screens;

/// <summary>
/// Every row of the table of §4.4 of the plan of continuous time, in both modes: what each player had open when someone took
/// the party to another map.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class TravellingTests
{
    public enum Opened
    {
        Buy,
        Sell,
        Deposit,
        Withdraw,
        GoldAmount,
        Conversation,
        Loot,
        MapBoard,
        StealingFromAnNpc,
        StealingFromAnAlly,
        Looking,
        Attacking,
        Stealing,
        TargetingWithAnAbility,
        TargetingWithAnItem,
        TargetingUnderTheInventory,
        PanelOfAnNpc,
        Inventory,
        Skills,
        ItemTarget,
        AbilityItemTarget,
        PauseMenu,
        SaveScreen
    }

    private readonly Blacksmith _blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
    private readonly BankVault _vault = new BankVault(Guid.NewGuid());
    private readonly MapBoard _board = new MapBoard(Guid.NewGuid());
    private readonly Hero _bo = new Hero(Guid.NewGuid(), "Bo", 100);

    public static TheoryData<Opened, TimeMode> Rows
    {
        get
        {
            TheoryData<Opened, TimeMode> data = new TheoryData<Opened, TimeMode>();
            foreach (Opened opened in Enum.GetValues<Opened>())
            {
                foreach (TimeMode timeMode in Enum.GetValues<TimeMode>())
                {
                    data.Add(opened, timeMode);
                }
            }
            return data;
        }
    }

    private RootScreen Create(TimeMode timeMode)
    {
        World world = new TestWorldBuilder().WithPlayer(_bo, new Point(5, 6))
                                            .WithInhabitant(_blacksmith, new Point(6, 5))
                                            .WithInhabitant(_vault, new Point(4, 5))
                                            .WithInhabitant(_board, new Point(5, 4))
                                            .Build();
        world.CurrentMap.AddItem(DemoItemFactory.Create(typeof(SparkWand)), new Point(5, 5), new EventBag());
        world.SetTimeMode(timeMode);
        return GameScreens.Create(new TestGameSession(world));
    }

    private void Open(RootScreen root, Opened opened)
    {
        switch (opened)
        {
            case Opened.Buy:
                root.OpenBuyScreen(_blacksmith);
                break;
            case Opened.Sell:
                root.OpenSellScreen(_blacksmith);
                break;
            case Opened.Deposit:
                root.OpenDepositScreen(_vault);
                break;
            case Opened.Withdraw:
                root.OpenWithdrawScreen(_vault);
                break;
            case Opened.GoldAmount:
                root.OpenDepositScreen(_vault);
                root.OpenGoldAmountScreen(root.DepositScreen);
                root.GoldAmountScreen.AmountField.Text = "12";
                break;
            case Opened.Conversation:
                root.MainScreen.SetState(new DialogState(root.MainScreen, root.World, root, _blacksmith));
                break;
            case Opened.Loot:
                root.OpenLootScreen(new Point(5, 5));
                break;
            case Opened.MapBoard:
                root.OpenMapBoardScreen(_board);
                break;
            case Opened.StealingFromAnNpc:
                root.OpenStealingScreen(_blacksmith);
                break;
            case Opened.StealingFromAnAlly:
                root.OpenStealingScreen(_bo);
                break;
            case Opened.Looking:
                root.MainScreen.SetState(new LookAtState(root.MainScreen, root.World, root));
                break;
            case Opened.Attacking:
                root.MainScreen.SetState(new AttackState(root.MainScreen, root.World, root));
                break;
            case Opened.Stealing:
                root.MainScreen.SetState(new StealingState(root.MainScreen, root.World, root));
                break;
            case Opened.TargetingWithAnAbility:
                root.MainScreen.SetState(new TileTargetAbilityState(root.MainScreen, root.World, root, new SparkAbility()));
                break;
            case Opened.TargetingWithAnItem:
                SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));
                root.Session.Hero.AddItem(wand);
                root.MainScreen.SetState(new TileTargetItemState(root.MainScreen, root.World, root, wand));
                break;
            case Opened.TargetingUnderTheInventory:
                root.MainScreen.SetState(new AttackState(root.MainScreen, root.World, root));
                root.OpenInventory();
                break;
            case Opened.PanelOfAnNpc:
                root.MainScreen.SetState(new LookAtState(root.MainScreen, root.World, root));
                root.MainScreen.InhabitantInfoScreen.SetInhabitant(_blacksmith);
                break;
            case Opened.Inventory:
                root.OpenInventory();
                break;
            case Opened.Skills:
                root.OpenSkillsScreen();
                break;
            case Opened.ItemTarget:
                root.SetActiveScreen(root.InventoryItemTargetScreen);
                break;
            case Opened.AbilityItemTarget:
                root.InventoryAbilityItemTargetScreen.SetOwner(root.Session.Hero, new RottingFeastAbility());
                root.SetActiveScreen(root.InventoryAbilityItemTargetScreen);
                break;
            case Opened.PauseMenu:
                root.OpenPauseMenu();
                break;
            case Opened.SaveScreen:
                root.OpenSaveGameScreen();
                break;
        }
    }

    private static void Travel(RootScreen root, PlayerCharacter traveller)
    {
        TileMap destination = new TestWorldBuilder().WithHeroAt(new Point(50, 50)).Build().CurrentMap;
        destination.RemoveInhabitant(destination.GetInhabitantAt(new Point(50, 50)));
        TileMap previous = root.World.CurrentMap;
        EventBag eventBag = new EventBag();
        Point arrival = root.World.ChangeMap(destination, new Point(10, 10), traveller);
        eventBag.AddEvent(new CharacterChangedMapEvent(traveller, previous, destination, arrival));
        GameScreens.Present(root, eventBag);
    }

    [Theory]
    [MemberData(nameof(Rows))]
    public void TakenAlong_EverythingClosesButThePauseAndTheSave(Opened opened, TimeMode timeMode)
    {
        RootScreen root = Create(timeMode);
        Open(root, opened);

        Travel(root, _bo);

        TopLevelScreen expected = opened switch
        {
            Opened.PauseMenu => root.PauseMenuScreen,
            Opened.SaveScreen => root.SaveGameScreen,
            _ => root.MainScreen,
        };
        Assert.Same(expected, root.ActiveScreen);
        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.DoesNotContain(root.MainScreen.MapScreen.ContainedScreen.Children, x => x is AnimatedScreenObject);
        Assert.DoesNotContain(root.MainScreen.MapScreen.ContainedScreen.Children.OfType<ScreenSurface>(), surface => surface.Width == 1 && surface.Height == 1);
        Assert.DoesNotContain(ScreenText.Lines(root.MainScreen.InhabitantInfoScreen), x => x.Contains("Rickard"));
        Assert.Contains("Bo took the party to another area", GameScreens.LogText(root));

        if (opened is Opened.GoldAmount)
        {
            root.GoldAmountScreen.SetStashScreen(root.DepositScreen);
            Assert.Equal(string.Empty, root.GoldAmountScreen.AmountField.Text);
        }
    }

    [Theory]
    [InlineData(TimeMode.TurnBased)]
    [InlineData(TimeMode.Continuous)]
    public void TheTraveller_AlsoClosesItsInventory_AndIsNotToldWhoTravelled(TimeMode timeMode)
    {
        RootScreen root = Create(timeMode);
        root.OpenInventory();

        Travel(root, root.Session.Hero);

        Assert.Same(root.MainScreen, root.ActiveScreen);
        Assert.DoesNotContain("took the party", GameScreens.LogText(root));
    }
}
