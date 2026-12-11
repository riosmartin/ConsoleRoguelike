using ConsoleRoguelike.Application.Commands;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Trading;
using ConsoleRoguelike.GameRules.Characters.Actions;

namespace ConsoleRoguelike.Application.Tests.Commands;

/// <summary>
/// <see cref="WalkCommand"/>, <see cref="PassCommand"/> and <see cref="PickUpItemsCommand"/>.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class CommandsTests
{
    private static readonly Point East = new Point(1, 0);
    private static readonly Point EastOfHero = new Point(6, 5);

    private (World World, RootScreen Root) Create(TileInhabitant inhabitantEastOfHero = null)
    {
        TestWorldBuilder builder = new TestWorldBuilder();
        if (inhabitantEastOfHero is not null)
            builder.WithInhabitant(inhabitantEastOfHero, EastOfHero);
        World world = builder.Build();
        return (world, GameScreens.Create(world));
    }

    [Fact]
    public void Walk_IntoAnEmptyTile_QueuesTheWalk()
    {
        (World world, RootScreen root) = Create();

        new WalkCommand(East).Execute(world, root);

        Assert.Equal(East, Assert.IsType<WalkAction>(world.Hero.GetAction(world)).Direction);
    }

    [Fact]
    public void Walk_IntoASignpost_QueuesReadingIt()
    {
        Signpost signpost = new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);
        (World world, RootScreen root) = Create(signpost);

        new WalkCommand(East).Execute(world, root);

        Assert.IsType<ReadSignpostAction>(world.Hero.GetAction(world));
    }

    [Fact]
    public void Walk_IntoABandit_QueuesAttackingIt()
    {
        (World world, RootScreen root) = Create(new Bandit(Guid.NewGuid(), "Bad"));

        new WalkCommand(East).Execute(world, root);

        Assert.Equal(EastOfHero, Assert.IsType<MeleeAttackAction>(world.Hero.GetAction(world)).Target);
    }

    [Fact]
    public void Walk_IntoATradeStand_OpensItsBuyScreen()
    {
        Blacksmith owner = new Blacksmith(Guid.NewGuid(), "Rickard");
        WeaponRack rack = new WeaponRack(Guid.NewGuid(), new ItemContainer(), 100, owner);
        (World world, RootScreen root) = Create(rack);

        new WalkCommand(East).Execute(world, root);

        Assert.Same(root.BuyScreen, root.ActiveScreen);
        Assert.Null(world.Hero.GetAction(world));
    }

    [Fact]
    public void Walk_IntoACharacterWithAConversation_StartsTheDialog()
    {
        (World world, RootScreen root) = Create(new Blacksmith(Guid.NewGuid(), "Rickard"));

        new WalkCommand(East).Execute(world, root);

        Assert.IsType<DialogState>(root.MainScreen.State);
        Assert.Null(world.Hero.GetAction(world));
    }

    [Fact]
    public void Walk_IntoAnotherAttackableCharacter_QueuesAttackingIt()
    {
        (World world, RootScreen root) = Create(new Citizen(Guid.NewGuid(), "Bob"));

        new WalkCommand(East).Execute(world, root);

        Assert.IsType<MeleeAttackAction>(world.Hero.GetAction(world));
    }

    [Fact]
    public void Pass_QueuesAPass()
    {
        (World world, RootScreen root) = Create();

        new PassCommand().Execute(world, root);

        Assert.IsType<PassAction>(world.Hero.GetAction(world));
    }

    [Fact]
    public void PickUp_NothingOnTheTile_DoesNothing()
    {
        (World world, RootScreen root) = Create();

        new PickUpItemsCommand().Execute(world, root);

        Assert.Null(world.Hero.GetAction(world));
        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Fact]
    public void PickUp_OneItem_QueuesLootingIt()
    {
        (World world, RootScreen root) = Create();
        Item apple = DemoItemFactory.Create(typeof(Apple));
        world.CurrentMap.AddItem(apple, new Point(5, 5), new EventBag());

        new PickUpItemsCommand().Execute(world, root);

        LootItemsFromTileAction loot = Assert.IsType<LootItemsFromTileAction>(world.Hero.GetAction(world));
        Assert.Equal(new[] { apple }, loot.Items);
        Assert.Equal(new Point(5, 5), loot.Position);
    }

    [Fact]
    public void PickUp_SeveralItems_OpensTheLootScreen()
    {
        (World world, RootScreen root) = Create();
        world.CurrentMap.AddItem(DemoItemFactory.Create(typeof(Apple)), new Point(5, 5), new EventBag());
        world.CurrentMap.AddItem(DemoItemFactory.Create(typeof(Apple)), new Point(5, 5), new EventBag());

        new PickUpItemsCommand().Execute(world, root);

        Assert.Same(root.LootScreen, root.ActiveScreen);
        Assert.Null(world.Hero.GetAction(world));
    }
}
