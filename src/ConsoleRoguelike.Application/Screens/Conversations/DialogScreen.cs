using ConsoleRoguelike.Application.Presentation.Descriptors.Conversations;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Conversations;

public class DialogScreen : MarginContainer
{
    public delegate void ChoiceSelectedNotification(ConversationChoice choice);
    public event ChoiceSelectedNotification OnChoiceSelected;

    private static readonly Point _screenSize = new Point(70, 20);

    private readonly CharacterPortraitScreen _characterPortraitScreen;
    private readonly Console _pageDisplayText;
    private readonly ScreenSurface _choiceList;
    
    private readonly Dialog _dialog;
    private readonly World _world;
    
    private int _selectedChoice = -1;
    public DialogScreen(string title, World world, Dialog dialog) : base(title, new ScreenSurface(_screenSize.X - 4, _screenSize.Y - 2))
    {
        _world = world;
        _dialog = dialog;

        _characterPortraitScreen = new CharacterPortraitScreen("NPC", 20, 10);
        _characterPortraitScreen.Parent = ContainedScreen;
        _characterPortraitScreen.Position = new(1, 0);
        _characterPortraitScreen.SetCharacter(dialog.Interlocutor);

        _pageDisplayText = new Console(ContainedScreen.Width - _characterPortraitScreen.Width - 3, _characterPortraitScreen.Height - 2);
        _pageDisplayText.Parent = ContainedScreen;
        _pageDisplayText.Position = new(_characterPortraitScreen.Position.X + _characterPortraitScreen.Width + 1, _characterPortraitScreen.Position.Y + 1);

        _choiceList = new ScreenSurface(ContainedScreen.Width - 2, ContainedScreen.Height - 2 - _characterPortraitScreen.Height);
        _choiceList.Parent = ContainedScreen;
        _choiceList.Position = new (0, _characterPortraitScreen.Position.X + _characterPortraitScreen.Height);
        _choiceList.MouseMove += OnChoiceMouseMove;
        _choiceList.MouseExit += OnChoiceMouseExit;
        _choiceList.MouseButtonClicked += OnChoiceMouseClicked;
    }

    private void HighlightChoice(int choice)
    {
        for (int i = 0; i < _choiceList.Width; i++)
        {
            _choiceList.SetBackground(i, choice, Color.AnsiWhiteBright);
            _choiceList.SetForeground(i, choice, Color.AnsiBlack);
        }
    }
    private void LowlightChoice(int choice)
    {
        for (int i = 0; i < _choiceList.Width; i++)
        {
            _choiceList.SetBackground(i, choice, Color.AnsiBlack);
            _choiceList.SetForeground(i, choice, Color.AnsiWhiteBright);
        }
    }

    private void OnChoiceMouseMove(object sender, MouseScreenObjectState mouseState)
    {
        if (mouseState.CellPosition.Y == _selectedChoice)
            return;

        if (_selectedChoice != -1)
        {
            LowlightChoice(_selectedChoice);
        }

        if (mouseState.CellPosition.Y < 0 || mouseState.CellPosition.Y >= _dialog.CurrentPage.Choices.Count)
        {
            _selectedChoice = -1;
            return;
        }

        _selectedChoice = mouseState.CellPosition.Y;
        HighlightChoice(_selectedChoice);
    }

    private void OnChoiceMouseExit(object sender, MouseScreenObjectState state)
    {
        if (_selectedChoice != -1)
        {
            LowlightChoice(_selectedChoice);
            _selectedChoice = -1;
        }
    }

    private void OnChoiceMouseClicked(object sender, MouseScreenObjectState state)
    {
        int choiceIndex = state.CellPosition.Y;
        if (state.IsOnScreenObject && choiceIndex >= 0 && choiceIndex < _dialog.CurrentPage.Choices.Count)
        {
            OnChoiceSelected.Invoke(_dialog.CurrentPage.Choices[choiceIndex]);
        }
    }

    private void OnCurrentPageChanged()
    {
        DrawDialog();
    }

    public void DrawDialog()
    {
        ContainedScreen.Fill(new ColoredGlyph(Color.Black, Color.Black, 178));
        _pageDisplayText.Clear();
        _choiceList.Clear();

        string pageDisplayText = GameIdentities.Instance.ConversationPageIdentityProvider.GetText(_world.Hero, _dialog.Interlocutor, _dialog.CurrentPage);
        ConversationDescriptor pageConversationDescriptor = new ConversationDescriptor(pageDisplayText);
        ColoredString parsedText = StringParsing.Parse(pageConversationDescriptor.GetDescription(_world.Hero, _dialog.Interlocutor));
        List<ColoredString> pageDisplayTextRows = parsedText.SplitElegantly(_pageDisplayText.Width - 4);
        for (int i = 0; i < pageDisplayTextRows.Count; i++) 
        {
            _pageDisplayText.Print(2, i, pageDisplayTextRows[i]);
        }

        
        for (int i = 0; i < _dialog.CurrentPage.Choices.Count; i++)
        {
            string choiceText = GameIdentities.Instance.ConversationChoiceIdentityProvider.GetText(_world.Hero, _dialog.Interlocutor, _dialog.CurrentPage.Choices[i]);
            ConversationDescriptor choiceConversationDescriptor = new ConversationDescriptor(choiceText);
            ColoredString choiceString = StringParsing.Parse(choiceConversationDescriptor.GetDescription(_world.Hero, _dialog.Interlocutor));
            _choiceList.Print(2, i, $"{i + 1}) {choiceString}");
        }

        
    }
}

