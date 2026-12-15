using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Banking;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Banking;

/// <summary>
/// The two ways of the stash, <see cref="DepositScreen"/> and <see cref="WithdrawScreen"/>, and the field for the gold.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class StashScreensTests
{
    private readonly Banker _banker = new Banker(Guid.NewGuid(), "Aldric");
    private readonly BankVault _vault = new BankVault(Guid.NewGuid());
    private readonly Item _sword = DemoItemFactory.Create(typeof(LongSword));
    private readonly World _world;
    private readonly RootScreen _root;
    private readonly PlayerCharacter _hero;

    public StashScreensTests()
    {
        _world = new TestWorldBuilder().WithInhabitant(_banker, new Point(9, 9)).WithInhabitant(_vault, new Point(12, 9)).Build();
        _hero = _world.Players[0];
        _hero.AlterGold(500 - _hero.Gold, new EventBag());
        _hero.AddItem(_sword);
        _root = GameScreens.Create(_world);
        _root.OpenStash(_banker);
    }

    private void Press(params Keys[] keys)
    {
        foreach (Keys key in keys)
        {
            GameScreens.Press(_root, key);
        }
    }

    [Fact]
    public void OpenStash_ListsWhatTheHeroCanDepositWithItsKeys()
    {
        Assert.Same(_root.DepositScreen, _root.ActiveScreen);
        Press(Keys.S);
        List<string> lines = ScreenText.Lines(_root.DepositScreen);

        Assert.Contains(lines, x => x.Contains("DEPOSIT"));
        Assert.Contains(lines, x => x.Contains("Long Sword"));
        Assert.Contains("[B] Deposit", lines);
        Assert.Contains("[G] Deposit gold", lines);
        Assert.Contains("[Q] Withdraw", lines);
        Assert.Contains(lines, x => x.Contains("Your Gold : $500 - Stash : $0"));
    }

    [Fact]
    public void Q_SwitchesBetweenDepositingAndWithdrawing()
    {
        Press(Keys.Q);
        Assert.Same(_root.WithdrawScreen, _root.ActiveScreen);
        Assert.Contains("[G] Withdraw gold", ScreenText.Lines(_root.WithdrawScreen));

        Press(Keys.Q);
        Assert.Same(_root.DepositScreen, _root.ActiveScreen);
    }

    [Fact]
    public void B_MovesTheSelectedItemsBothWays()
    {
        Press(Keys.S, Keys.B);
        Assert.True(_vault.HasItem(_sword));
        Assert.DoesNotContain(ScreenText.Lines(_root.DepositScreen), x => x.Contains("Long Sword"));
        Assert.Contains("You deposited", GameScreens.LogText(_root));

        Press(Keys.Q, Keys.S, Keys.B);
        Assert.True(_hero.HasItem(_sword));
        Assert.Empty(_vault.GetItems());
        Assert.Contains("You withdrew", GameScreens.LogText(_root));
    }

    [Fact]
    public void B_AnEquippedItem_IsUnequippedFirst()
    {
        _hero.EquipItem(_sword, BodyPart.MainHand, new EventBag());

        Press(Keys.S, Keys.B);

        Assert.Null(_hero.GetEquipment(BodyPart.MainHand));
        Assert.True(_vault.HasItem(_sword));
    }

    [Fact]
    public void B_WithoutSelection_DoesNothing()
    {
        Press(Keys.B);

        Assert.True(_hero.HasItem(_sword));
    }

    [Fact]
    public void G_AsksForTheAmountOverTheStash_AndMovesIt()
    {
        Press(Keys.G);
        Assert.Same(_root.GoldAmountScreen, _root.ActiveScreen);
        Assert.True(_root.DepositScreen.IsVisible);

        _root.GoldAmountScreen.AmountField.Text = "120";
        Press(Keys.Enter);

        Assert.Same(_root.DepositScreen, _root.ActiveScreen);
        Assert.Equal((380, 120), (_hero.Gold, _vault.Gold));
        Assert.Contains(ScreenText.Lines(_root.DepositScreen), x => x.Contains("Your Gold : $380 - Stash : $120"));
        Assert.Contains("You deposited $120", GameScreens.LogText(_root));

        Press(Keys.Q, Keys.G);
        _root.GoldAmountScreen.AmountField.Text = "20";
        Press(Keys.Enter);

        Assert.Equal((400, 100), (_hero.Gold, _vault.Gold));
        Assert.Contains("You withdrew $20", GameScreens.LogText(_root));
    }

    [Fact]
    public void G_TheWholeGold_IsAllowed()
    {
        Press(Keys.G);
        _root.GoldAmountScreen.AmountField.Text = "500";
        Press(Keys.Enter);

        Assert.Equal((0, 500), (_hero.Gold, _vault.Gold));
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("501")]
    public void G_AnAmountThatIsntAboveZeroAndUpToWhatThereIs_MovesNothing(string amount)
    {
        Press(Keys.G);
        _root.GoldAmountScreen.AmountField.Text = amount;

        Press(Keys.Enter);

        Assert.Same(_root.GoldAmountScreen, _root.ActiveScreen);
        Assert.Equal((500, 0), (_hero.Gold, _vault.Gold));
        Assert.Equal(amount == "501" ? "There isn't enough gold" : "", _root.GoldAmountScreen.Status);
    }

    [Fact]
    public void G_OnlyTakesDigits()
    {
        Press(Keys.G);

        Press(Keys.D4, Keys.A, Keys.Space, Keys.D2);

        Assert.Equal("42", _root.GoldAmountScreen.AmountField.Text);
    }

    [Fact]
    public void Escape_GoesBackToTheStash_AndThenToTheMap()
    {
        Press(Keys.G, Keys.Escape);
        Assert.Same(_root.DepositScreen, _root.ActiveScreen);

        Press(Keys.Escape);
        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void AnotherPlayerChangesTheStash_TheScreenFollowsIt()
    {
        Press(Keys.Q);
        Assert.DoesNotContain(ScreenText.Lines(_root.WithdrawScreen), x => x.Contains("Apple"));

        Item apple = DemoItemFactory.Create(typeof(Apple));
        _vault.AddItem(apple);
        _vault.AlterGold(77, new EventBag());
        _root.OnWorldUpdated();

        List<string> lines = ScreenText.Lines(_root.WithdrawScreen);
        Assert.Contains(lines, x => x.Contains("Apple"));
        Assert.Contains(lines, x => x.Contains("Stash : $77"));

        _vault.RemoveItem(apple);
        _root.OnWorldUpdated();
        Assert.DoesNotContain(ScreenText.Lines(_root.WithdrawScreen), x => x.Contains("Apple"));
    }

    [Fact]
    public void AnotherPlayerTakesTheGoldWhileItIsWritten_IsRefused()
    {
        _vault.AlterGold(80, new EventBag());
        Press(Keys.Q, Keys.G);
        _root.GoldAmountScreen.AmountField.Text = "80";
        _vault.AlterGold(-50, new EventBag());
        _root.OnWorldUpdated();

        Press(Keys.Enter);

        Assert.Equal((500, 30), (_hero.Gold, _vault.Gold));
        Assert.Equal("There isn't enough gold", _root.GoldAmountScreen.Status);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PartyBecomesWanted_TheStashClosesWithTheMessage(bool writingGold)
    {
        if (writingGold)
            Press(Keys.G);

        _world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());
        _root.OnWorldUpdated();

        Assert.Same(_root.MainScreen, _root.ActiveScreen);
        Assert.Contains("Banker Aldric doesn't want to trade with you", GameScreens.LogText(_root));
    }

    [Fact]
    public void VaultLeftInAnotherMap_TheStashCloses()
    {
        _world.CurrentMap.RemoveInhabitant(_vault);

        _root.OnWorldUpdated();

        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void OpenStash_WhenWanted_OnlySaysIt()
    {
        Press(Keys.Escape);
        _world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());

        _root.OpenStash(_banker);

        Assert.Same(_root.MainScreen, _root.ActiveScreen);
        Assert.Contains("Banker Aldric doesn't want to trade with you", GameScreens.LogText(_root));
    }
}
