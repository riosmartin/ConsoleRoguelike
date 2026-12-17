using ConsoleRoguelike.Application.Commands;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.Demo.Inhabitants.MapBoards;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.Demo.Items.Instances.Food;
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

    /// <summary>
    /// Places the character next to the hero once the game is already waiting for the player, so it hasn't moved yet.
    /// </summary>
    private (World World, RootScreen Root) CreateNextTo(Type characterType, params object[] arguments)
    {
        (World world, RootScreen root) = Create();
        world.CurrentMap.AddInhabitant((TileInhabitant)Activator.CreateInstance(characterType, arguments), EastOfHero);
        return (world, root);
    }

    [Fact]
    public void Walk_IntoAnEmptyTile_QueuesTheWalk()
    {
        (World world, RootScreen root) = Create();

        new WalkCommand(East).Execute(world, root);

        Assert.Equal(East, Assert.IsType<WalkAction>(world.Players[0].GetAction(world)).Direction);
    }

    [Fact]
    public void Walk_IntoASignpost_QueuesReadingIt()
    {
        Signpost signpost = new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);
        (World world, RootScreen root) = Create(signpost);

        new WalkCommand(East).Execute(world, root);

        Assert.IsType<ReadSignpostAction>(world.Players[0].GetAction(world));
    }

    [Fact]
    public void Walk_IntoTheMapBoard_OpensItAlsoForWhoIsWanted()
    {
        (World world, RootScreen root) = Create(new MapBoard(Guid.NewGuid()));
        world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());

        new WalkCommand(East).Execute(world, root);

        Assert.Same(root.MapBoardScreen, root.ActiveScreen);
        Assert.Null(world.Players[0].GetAction(world));
    }

    [Theory]
    [InlineData(true, false, false)]
    [InlineData(true, true, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    public void Walk_IntoTheVault_OnlyOpensItWithoutABankerAndWithoutBeingWanted(bool bankerLives, bool wanted, bool opens)
    {
        (World world, RootScreen root) = Create(new BankVault(Guid.NewGuid()));
        if (bankerLives)
            world.CurrentMap.AddInhabitant(new Banker(Guid.NewGuid(), "Aldric"), new Point(20, 20));
        if (wanted)
            world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());

        new WalkCommand(East).Execute(world, root);

        Assert.Same(opens ? (TopLevelScreen)root.DepositScreen : root.MainScreen, root.ActiveScreen);
        Assert.Null(world.Players[0].GetAction(world));
        Assert.Equal(!opens, GameScreens.LogText(root).Contains("Bank Vault is in your way"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Walk_IntoTheTownCrier_TalksUnlessWanted(bool wanted)
    {
        (World world, RootScreen root) = CreateNextTo(typeof(TownCrier), Guid.NewGuid(), "Tobias");
        if (wanted)
            world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());

        new WalkCommand(East).Execute(world, root);

        Assert.Equal(!wanted, root.MainScreen.State is DialogState);
        Assert.Equal(wanted, GameScreens.LogText(root).Contains("Town Crier Tobias doesn't want to talk to you"));
        Assert.Null(world.Players[0].GetAction(world));
    }

    [Fact]
    public void Walk_IntoABandit_QueuesAttackingIt()
    {
        (World world, RootScreen root) = Create(new Bandit(Guid.NewGuid(), "Bad"));

        new WalkCommand(East).Execute(world, root);

        Assert.Equal(EastOfHero, Assert.IsType<MeleeAttackAction>(world.Players[0].GetAction(world)).Target);
    }

    [Fact]
    public void Walk_IntoACharacterWhoseEnemiesIncludeThePlayerFaction_QueuesAttackingIt()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        citizen.AddEnemyFaction(CharacterFaction.Player);
        (World world, RootScreen root) = Create(citizen);

        new WalkCommand(East).Execute(world, root);

        Assert.Equal(EastOfHero, Assert.IsType<MeleeAttackAction>(world.Players[0].GetAction(world)).Target);
    }

    [Fact]
    public void Walk_IntoACharacterOfAFactionTheHeroMadeAnEnemy_QueuesAttackingIt()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        (World world, RootScreen root) = Create(citizen);
        world.Players[0].AddEnemyFaction(CharacterFaction.Citizen);

        new WalkCommand(East).Execute(world, root);

        Assert.Equal(EastOfHero, Assert.IsType<MeleeAttackAction>(world.Players[0].GetAction(world)).Target);
    }

    [Fact]
    public void Walk_IntoAPeacefulCharacterTheHeroIsPersonallyHostileTo_IsBlocked()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        (World world, RootScreen root) = Create(citizen);
        world.Players[0].BecomeHostileTo(citizen, new EventBag());

        new WalkCommand(East).Execute(world, root);

        Assert.Null(world.Players[0].GetAction(world));
        Assert.Contains("Citizen Bob is in your way", GameScreens.LogText(root));
    }

    [Fact]
    public void Walk_IntoAnotherPlayer_IsBlocked()
    {
        (World world, RootScreen root) = Create(new Hero(Guid.NewGuid(), "Friend", 100));

        new WalkCommand(East).Execute(world, root);

        Assert.Null(world.Players[0].GetAction(world));
        Assert.Contains("Hero Friend is in your way", GameScreens.LogText(root));
    }

    [Fact]
    public void Walk_IntoAHeadstone_QueuesResurrectingItsPlayer()
    {
        Headstone headstone = new Headstone(Guid.NewGuid(), new Hero(Guid.NewGuid(), "Friend", 100));
        (World world, RootScreen root) = Create(headstone);

        new WalkCommand(East).Execute(world, root);

        Assert.Same(headstone, Assert.IsType<ResurrectAction>(world.Players[0].GetAction(world)).Headstone);
    }

    [Fact]
    public void Walk_IntoACharacterWithAConversation_StartsTheDialog()
    {
        (World world, RootScreen root) = Create(new Blacksmith(Guid.NewGuid(), "Rickard"));

        new WalkCommand(East).Execute(world, root);

        Assert.IsType<DialogState>(root.MainScreen.State);
        Assert.Null(world.Players[0].GetAction(world));
    }

    [Theory]
    [InlineData(typeof(Wolf))]
    [InlineData(typeof(Bunny))]
    [InlineData(typeof(GiantRat))]
    public void Walk_IntoAWildAnimal_QueuesAttackingIt(Type animalType)
    {
        (World world, RootScreen root) = CreateNextTo(animalType, Guid.NewGuid());

        new WalkCommand(East).Execute(world, root);

        Assert.Equal(EastOfHero, Assert.IsType<MeleeAttackAction>(world.Players[0].GetAction(world)).Target);
    }

    [Fact]
    public void Walk_IntoAPeacefulCitizenWithoutConversation_IsBlocked()
    {
        (World world, RootScreen root) = CreateNextTo(typeof(Citizen), Guid.NewGuid(), "Bob");

        new WalkCommand(East).Execute(world, root);

        Assert.Null(world.Players[0].GetAction(world));
        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.Contains("Citizen Bob is in your way", GameScreens.LogText(root));
    }

    [Theory]
    [InlineData(typeof(Citizen))]
    [InlineData(typeof(Guard))]
    [InlineData(typeof(Blacksmith))]
    public void Walk_IntoAHostileCitizen_QueuesAttackingIt(Type characterType)
    {
        (World world, RootScreen root) = CreateNextTo(characterType, Guid.NewGuid(), "Bob");
        ((Character)world.CurrentMap.GetInhabitantAt(EastOfHero)).BecomeHostileTo(world.Players[0], new EventBag());

        new WalkCommand(East).Execute(world, root);

        Assert.Equal(EastOfHero, Assert.IsType<MeleeAttackAction>(world.Players[0].GetAction(world)).Target);
        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Fact]
    public void Walk_WhenTheCitizensAreHostile_AttacksTheGuardsButStillTalksToTheBlacksmith()
    {
        (World world, RootScreen root) = CreateNextTo(typeof(Guard), Guid.NewGuid(), "Bob");
        world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());
        new WalkCommand(East).Execute(world, root);
        Assert.IsType<MeleeAttackAction>(world.Players[0].GetAction(world));

        (world, root) = CreateNextTo(typeof(Blacksmith), Guid.NewGuid(), "Bob");
        world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());
        new WalkCommand(East).Execute(world, root);
        Assert.IsType<DialogState>(root.MainScreen.State);
    }

    [Fact]
    public void Pass_QueuesAPass()
    {
        (World world, RootScreen root) = Create();

        new PassCommand().Execute(world, root);

        Assert.IsType<PassAction>(world.Players[0].GetAction(world));
    }

    [Fact]
    public void PickUp_NothingOnTheTile_DoesNothing()
    {
        (World world, RootScreen root) = Create();

        new PickUpItemsCommand().Execute(world, root);

        Assert.Null(world.Players[0].GetAction(world));
        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Fact]
    public void PickUp_OneItem_QueuesLootingIt()
    {
        (World world, RootScreen root) = Create();
        Item apple = DemoItemFactory.Create(typeof(Apple));
        world.CurrentMap.AddItem(apple, new Point(5, 5), new EventBag());

        new PickUpItemsCommand().Execute(world, root);

        LootItemsFromTileAction loot = Assert.IsType<LootItemsFromTileAction>(world.Players[0].GetAction(world));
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
        Assert.Null(world.Players[0].GetAction(world));
    }

    [Fact]
    public void Walk_IntoAnEnemy_NamesItAsTheIntendedTarget()
    {
        Bandit bandit = new Bandit(Guid.NewGuid(), "Bad");
        (World world, RootScreen root) = Create(bandit);

        new WalkCommand(new Point(1, 0)).Execute(world, root);

        Assert.Same(bandit, Assert.IsType<MeleeAttackAction>(world.Players[0].GetAction(world)).IntendedTarget);
    }
}
