using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Actions;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Main.States;

[Collection(SadConsoleCollection.Name)]
public class DialogStateTests
{
    private readonly Blacksmith _blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");

    private RootScreen TalkToTheBlacksmith()
    {
        RootScreen root = GameScreens.Create(new TestWorldBuilder().WithInhabitant(_blacksmith, new Point(6, 5)).Build());
        GameScreens.Press(root, Keys.D);
        Assert.IsType<DialogState>(root.MainScreen.State);
        return root;
    }

    private static int ChoiceIndex<T>(Blacksmith blacksmith)
    {
        return blacksmith.Conversation.HomePage.Choices.FindIndex(x => x is T);
    }

    [Fact]
    public void WalkingIntoACharacterWithAConversation_ShowsTheDialogWithItsChoices()
    {
        RootScreen root = TalkToTheBlacksmith();

        List<string> lines = ScreenText.Lines(root.MainScreen);

        Assert.Contains(lines, x => x.StartsWith("1)"));
        Assert.Contains(lines, x => x.StartsWith($"{_blacksmith.Conversation.HomePage.Choices.Count})"));
    }

    [Fact]
    public void NumberKey_QueuesExecutingThatChoice()
    {
        RootScreen root = TalkToTheBlacksmith();

        Assert.True(root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.D1)));

        ExecuteConversationChoiceAction action = Assert.IsType<ExecuteConversationChoiceAction>(root.Session.Hero.GetAction(root.World));
        Assert.Same(_blacksmith.Conversation.HomePage.Choices[0], action.Choice);
        Assert.Same(_blacksmith, action.Dialog.Interlocutor);
    }

    [Fact]
    public void NumberKey_WithoutThatChoice_IsNotHandled()
    {
        RootScreen root = TalkToTheBlacksmith();

        Assert.False(root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.D9)));
        Assert.Null(root.Session.Hero.GetAction(root.World));
    }

    [Fact]
    public void ByeChoice_ClosesTheDialog()
    {
        RootScreen root = TalkToTheBlacksmith();

        GameScreens.Press(root, Keys.D1 + ChoiceIndex<ByeConversationChoice>(_blacksmith));

        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.DoesNotContain(ScreenText.Lines(root.MainScreen), x => x.StartsWith("1)"));
    }

    [Fact]
    public void Guard_SaysItsOnlyLineAndTheOnlyChoiceLeavesTheConversation()
    {
        RootScreen root = GameScreens.Create(new TestWorldBuilder().Build());
        root.World.CurrentMap.AddInhabitant(new Guard(Guid.NewGuid(), "Tom"), new Point(6, 5));

        root.ProcessKeyboard(KeyboardInput.Press(Keys.D));

        Assert.IsType<DialogState>(root.MainScreen.State);
        string text = string.Join(" ", ScreenText.Lines(root.MainScreen).Select(x => x.Trim()));
        Assert.Contains("I'm a guard defending the city from", text);
        Assert.Contains("criminals!", text);
        Assert.Equal("1) [Leave]", Assert.Single(ScreenText.Lines(root.MainScreen), x => x.Length > 1 && char.IsDigit(x[0]) && x[1] == ')'));

        GameScreens.Press(root, Keys.D1);

        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.DoesNotContain(ScreenText.Lines(root.MainScreen), x => x.StartsWith("1)"));
    }

    [Fact]
    public void TradeChoice_OpensTheBuyScreenForTheInterlocutor()
    {
        RootScreen root = TalkToTheBlacksmith();

        GameScreens.Press(root, Keys.D1 + ChoiceIndex<TradeConversationChoice>(_blacksmith));

        Assert.Same(root.BuyScreen, root.ActiveScreen);
    }

    [Fact]
    public void PageChoice_ShowsTheNewPage()
    {
        RootScreen root = TalkToTheBlacksmith();
        string homeText = ScreenText.All(root.MainScreen);
        int pageChoice = _blacksmith.Conversation.HomePage.Choices.FindIndex(x => x is not ByeConversationChoice && x is not TradeConversationChoice);

        GameScreens.Press(root, Keys.D1 + pageChoice);

        Assert.IsType<DialogState>(root.MainScreen.State);
        Assert.NotEqual(homeText, ScreenText.All(root.MainScreen));
    }

    [Fact]
    public void Escape_ClosesTheDialog()
    {
        RootScreen root = TalkToTheBlacksmith();

        Assert.True(root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.Escape)));

        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Fact]
    public void OtherKeysAndMouse_AreIgnored()
    {
        RootScreen root = TalkToTheBlacksmith();
        MainScreenState state = root.MainScreen.State;

        Assert.False(state.ProcessKeyboard(KeyboardInput.Press(Keys.Z)));
        state.OnTileClicked(new Point(1, 1));
        state.OnTileMouseOver(new Point(1, 1));
        state.OnFinishedPresentingEvents();

        Assert.Same(state, root.MainScreen.State);
    }

    private (RootScreen Root, TestGameSession Session) TalkToTheBlacksmithWithOthers()
    {
        TestGameSession session = new TestGameSession(new TestWorldBuilder().WithInhabitant(_blacksmith, new Point(6, 5)).WithPlayer(new Hero(Guid.NewGuid(), "Bo", 100), new Point(8, 8)).Build());
        RootScreen root = GameScreens.Create(session);
        GameScreens.Press(root, Keys.D);
        Assert.IsType<DialogState>(root.MainScreen.State);
        session.CanPlay = false;
        return (root, session);
    }

    [Fact]
    public void ByeChoice_OutsideTheTurn_ClosesTheDialogHere()
    {
        (RootScreen root, TestGameSession _) = TalkToTheBlacksmithWithOthers();

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.D1 + ChoiceIndex<ByeConversationChoice>(_blacksmith)));

        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.Null(root.Session.Hero.GetAction(root.World));
        Assert.DoesNotContain("It's not your turn", GameScreens.LogText(root));
    }

    [Fact]
    public void TradeChoice_OutsideTheTurn_OpensTheShopHere()
    {
        (RootScreen root, TestGameSession _) = TalkToTheBlacksmithWithOthers();

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.D1 + ChoiceIndex<TradeConversationChoice>(_blacksmith)));

        Assert.Same(root.BuyScreen, root.ActiveScreen);
        Assert.Same(_blacksmith, root.BuyScreen.Seller);
    }

    [Fact]
    public void OtherChoices_OutsideTheTurn_AreRefused()
    {
        (RootScreen root, TestGameSession _) = TalkToTheBlacksmithWithOthers();
        int pageChoice = _blacksmith.Conversation.HomePage.Choices.FindIndex(x => x is not ByeConversationChoice && x is not TradeConversationChoice);

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.D1 + pageChoice));

        Assert.IsType<DialogState>(root.MainScreen.State);
        Assert.Contains("It's not your turn", GameScreens.LogText(root));
    }

    [Fact]
    public void ChoiceExecutedOnTheServersCopy_ShowsItsNewPage()
    {
        RootScreen root = TalkToTheBlacksmith();
        DialogState state = (DialogState)root.MainScreen.State;
        string homeText = ScreenText.All(root.MainScreen);
        ConversationChoice pageChoice = _blacksmith.Conversation.HomePage.Choices.First(x => x is not ByeConversationChoice && x is not TradeConversationChoice);
        Dialog copy = new Dialog(_blacksmith);
        pageChoice.Execute(copy, root.World, new EventBag());

        state.AfterChoiceExecuted(copy, pageChoice);

        Assert.NotEqual(homeText, ScreenText.All(root.MainScreen));
        Assert.Contains(copy.CurrentPage.Choices.Count + ")", ScreenText.All(root.MainScreen));
    }

    [Fact]
    public void SpeakerLeftBehind_ClosesTheDialog()
    {
        RootScreen root = TalkToTheBlacksmith();

        root.World.ChangeMap(new TileMap(new Tile[20, 20]), new Point(1, 1), root.World.Players[0]);
        root.OnWorldUpdated();

        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.DoesNotContain(ScreenText.Lines(root.MainScreen), x => x.StartsWith("1)"));
    }

    [Fact]
    public void WorldUpdated_WithTheSpeakerStillHere_KeepsTheDialog()
    {
        RootScreen root = TalkToTheBlacksmith();

        root.OnWorldUpdated();

        Assert.IsType<DialogState>(root.MainScreen.State);
    }

    [Fact]
    public void TradeChoice_WhenThePartyIsWanted_IsRefusedInTheLog()
    {
        RootScreen root = TalkToTheBlacksmith();
        root.World.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());

        GameScreens.Press(root, Keys.D1 + ChoiceIndex<TradeConversationChoice>(_blacksmith));

        Assert.Same(root.MainScreen, root.ActiveScreen);
        Assert.Contains("Blacksmith Rickard doesn't want to trade with you", GameScreens.LogText(root));
    }

    [Theory]
    [InlineData(typeof(ByeConversationChoice), false)]
    [InlineData(typeof(ByeConversationChoice), true)]
    [InlineData(typeof(TradeConversationChoice), false)]
    [InlineData(typeof(TradeConversationChoice), true)]
    public void AnotherPlayersChoice_DoesNotTouchTheHerosConversation(Type choiceType, bool withTheSameSpeaker)
    {
        Hero bo = new Hero(Guid.NewGuid(), "Bo", 100);
        Blacksmith otherSpeaker = new Blacksmith(Guid.NewGuid(), "Voldo");
        World world = new TestWorldBuilder().WithInhabitant(_blacksmith, new Point(6, 5))
                                            .WithInhabitant(otherSpeaker, new Point(9, 8))
                                            .WithPlayer(bo, new Point(8, 8))
                                            .Build();
        RootScreen root = GameScreens.Create(new TestGameSession(world));
        GameScreens.Press(root, Keys.D);
        MainScreenState conversation = Assert.IsType<DialogState>(root.MainScreen.State);
        Dialog othersDialog = new Dialog(withTheSameSpeaker ? _blacksmith : otherSpeaker);
        ConversationChoice choice = othersDialog.CurrentPage.Choices.First(x => choiceType.IsInstanceOfType(x));
        EventBag eventBag = new EventBag();

        new ExecuteConversationChoiceAction(othersDialog, choice).Perform(bo, world, eventBag);
        GameScreens.Present(root, eventBag);

        Assert.Same(conversation, root.MainScreen.State);
        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Fact]
    public void TheHerosChoice_AnsweredAfterTalkingToSomeoneElse_DoesNotTouchTheNewConversation()
    {
        Blacksmith previousSpeaker = new Blacksmith(Guid.NewGuid(), "Voldo");
        World world = new TestWorldBuilder().WithInhabitant(_blacksmith, new Point(6, 5)).WithInhabitant(previousSpeaker, new Point(4, 5)).Build();
        RootScreen root = GameScreens.Create(world);
        GameScreens.Press(root, Keys.D);
        Dialog previousDialog = new Dialog(previousSpeaker);
        EventBag eventBag = new EventBag();

        new ExecuteConversationChoiceAction(previousDialog, previousDialog.CurrentPage.Choices.First(x => x is TradeConversationChoice)).Perform(root.Session.Hero, world, eventBag);
        GameScreens.Present(root, eventBag);

        Assert.IsType<DialogState>(root.MainScreen.State);
        Assert.Same(root.MainScreen, root.ActiveScreen);
    }
}
