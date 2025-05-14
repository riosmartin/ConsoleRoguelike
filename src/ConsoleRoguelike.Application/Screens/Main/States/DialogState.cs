using ConsoleRoguelike.Application.Screens.Conversations;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class DialogState : MainScreenState
{
    private readonly DialogScreen _dialogScreen;
    private readonly Character _interlocutor;
    public DialogState(MainScreen mainScreen, 
                       World world, 
                       RootScreen rootScreen,
                       Character interlocutor) : base(mainScreen, world, rootScreen)
    {
        if (interlocutor.Conversation is null)
        {
            //Show null conversation screen? Or throw Exception?
        }
        _interlocutor = interlocutor;
        _dialogScreen = new DialogScreen("Dialog", world, interlocutor);
        _dialogScreen.Parent = mainScreen;
        _dialogScreen.Position = new Point(mainScreen.MapScreen.Width / 2 - _dialogScreen.Width / 2, mainScreen.MapScreen.Height / 2 - _dialogScreen.Height / 2);
        _dialogScreen.IsVisible = true;
        _dialogScreen.DrawDialog();
        _dialogScreen.OnExitedDialog += OnExitedDialog;
        _dialogScreen.OnChoiceSelected += OnChoiceSelected;
    }

    private void OnChoiceSelected(ConversationChoice choice)
    {
        EventBag eventBag = new EventBag();
        choice.Execute(_interlocutor.Conversation, _world, eventBag);
        _rootScreen.EventPresentationEngine.AddEvents(eventBag);
        if (choice.NextPage == -1)
        {
            //_main
        }
        else
        {
            //SetCurrentPage(_conversation.GetPage(choice.NextPage));
        }
    }

    private void OnExitedDialog()
    {
        _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
    }

    public override void OnFinishedPresentingEvents()
    {
        //Do nothing
    }

    public override void OnStateActivated()
    {
        _dialogScreen.IsVisible = true;
    }

    public override void OnStateDeactivated()
    {
        //Hide DialogScreen
    }

    public override void OnTileClicked(Point tilePosition)
    {
        //Do nothing
    }

    public override void OnTileMouseOver(Point tilePosition)
    {
        //Do nothing
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        //Scroll through options?
        //Esc should return to DefaultState
        return true;
    }
}

