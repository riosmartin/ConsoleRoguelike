using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Screens.Conversations;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.Conversations.Choices;

namespace ConsoleRoguelike.Application.Tests.Screens.Conversations;

[Collection(SadConsoleCollection.Name)]
public class DialogScreenTests
{
    private readonly Blacksmith _blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
    private readonly World _world;
    private readonly Dialog _dialog;
    private readonly DialogScreen _screen;

    public DialogScreenTests()
    {
        HeadlessGameHost.Start();
        _world = new TestWorldBuilder().WithInhabitant(_blacksmith, new Point(6, 5)).Build();
        _dialog = new Dialog(_blacksmith);
        _screen = new DialogScreen("Dialog", _world, _world.Players[0], _dialog);
        _screen.DrawDialog();
    }

    private IScreenSurface ChoiceList()
    {
        return _screen.ContainedScreen.Children.OfType<IScreenSurface>().Last();
    }

    [Fact]
    public void DrawDialog_ShowsThePageTextAndTheNumberedChoices()
    {
        List<string> lines = ScreenText.Lines(_screen);
        string pageText = GameIdentities.Instance.ConversationPageIdentityProvider.GetText(_world.Players[0], _blacksmith, _dialog.CurrentPage);

        Assert.Contains(lines, x => pageText.StartsWith(x.Substring(0, Math.Min(10, x.Length))));
        for (int i = 0; i < _dialog.CurrentPage.Choices.Count; i++)
        {
            string choiceText = GameIdentities.Instance.ConversationChoiceIdentityProvider.GetText(_world.Players[0], _blacksmith, _dialog.CurrentPage.Choices[i]);
            Assert.Contains($"{i + 1}) {choiceText}", lines);
        }
        Assert.Equal("Dialog", _screen.Title);
    }

    [Fact]
    public void DrawDialog_AfterAPageChange_ShowsTheNewPage()
    {
        string before = ScreenText.All(_screen);
        ConversationChoice storyChoice = _dialog.CurrentPage.Choices.OfType<ChangePageConversationChoice>().First();
        storyChoice.Execute(_dialog, _world, new EventBag());

        _screen.DrawDialog();

        Assert.NotEqual(before, ScreenText.All(_screen));
        Assert.Contains(ScreenText.Lines(_screen), x => x.StartsWith("1)"));
        Assert.DoesNotContain(ScreenText.Lines(_screen), x => x.StartsWith($"{_dialog.CurrentPage.Choices.Count + 1})"));
    }

    [Fact]
    public void ClickingAChoice_RaisesItsSelection()
    {
        List<ConversationChoice> selected = new List<ConversationChoice>();
        _screen.OnChoiceSelected += selected.Add;

        MouseInput.Click(ChoiceList(), new Point(3, 1));

        Assert.Equal(new[] { _dialog.CurrentPage.Choices[1] }, selected);
    }

    [Fact]
    public void ClickingBelowTheChoices_SelectsNothing()
    {
        List<ConversationChoice> selected = new List<ConversationChoice>();
        _screen.OnChoiceSelected += selected.Add;

        MouseInput.Click(ChoiceList(), new Point(3, _dialog.CurrentPage.Choices.Count + 1));

        Assert.Empty(selected);
    }

    [Fact]
    public void HoveringAChoice_HighlightsItUntilTheMouseLeaves()
    {
        IScreenSurface choices = ChoiceList();

        MouseInput.MoveTo(choices, new Point(3, 0));
        Assert.Equal(Color.AnsiWhiteBright, choices.Surface[3, 0].Background);

        MouseInput.MoveTo(choices, new Point(3, 1));
        Assert.Equal(Color.AnsiBlack, choices.Surface[3, 0].Background);
        Assert.Equal(Color.AnsiWhiteBright, choices.Surface[3, 1].Background);

        MouseInput.MoveTo(choices, new Point(3, _dialog.CurrentPage.Choices.Count + 1));
        Assert.Equal(Color.AnsiBlack, choices.Surface[3, 1].Background);

        MouseInput.MoveTo(choices, new Point(3, 0));
        MouseInput.MoveAway(choices);
        Assert.Equal(Color.AnsiBlack, choices.Surface[3, 0].Background);
    }
}
