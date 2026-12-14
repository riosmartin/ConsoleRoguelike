using ConsoleRoguelike.Application.Screens.Conversations;
using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Trades;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class DialogState : MainScreenState
{
    private readonly DialogScreen _dialogScreen;
    private readonly Dialog _dialog;
    public DialogState(MainScreen mainScreen, 
                       World world, 
                       RootScreen rootScreen,
                       Character interlocutor) : base(mainScreen, world, rootScreen)
    {
        if (interlocutor.Conversation is null)
        {
            //Show null conversation screen? Or throw Exception?
        }
        _dialog = new Dialog(interlocutor);
        _dialogScreen = new DialogScreen(GameTexts.Instance.Get("ui-dialog-title"), world, rootScreen.Session.Hero, _dialog);
        _dialogScreen.Parent = mainScreen;
        _dialogScreen.Position = new Point(mainScreen.MapScreen.Width / 2 - _dialogScreen.Width / 2, mainScreen.MapScreen.Height / 2 - _dialogScreen.Height / 2);
        _dialogScreen.IsVisible = true;
        _dialogScreen.DrawDialog();
        _dialogScreen.OnChoiceSelected += OnChoiceSelected;
    }

    private void OnChoiceSelected(ConversationChoice choice)
    {
        //Saying bye and opening the shop change nothing in the world, so they don't wait for the hero's turn.
        if (!_rootScreen.Session.IsMyTurn && (choice is ByeConversationChoice || choice is TradeConversationChoice))
        {
            AfterChoiceExecuted(choice);
            return;
        }

        _rootScreen.Session.SubmitAction(new ExecuteConversationChoiceAction(_dialog, choice));
    }

    /// <summary>
    /// Follows the dialog the choice was executed on. Played through a server, that is a copy of this one, which got the new page.
    /// </summary>
    public void AfterChoiceExecuted(Dialog executedDialog, ConversationChoice choice)
    {
        if (executedDialog != _dialog && executedDialog.Interlocutor == _dialog.Interlocutor)
            _dialog.SetPage(executedDialog.CurrentPage, new EventBag());

        AfterChoiceExecuted(choice);
    }

    private void AfterChoiceExecuted(ConversationChoice choice)
    {
        if (choice is ByeConversationChoice)
        {
            CloseDialog();
        }
        else if (choice is TradeConversationChoice)
        {
            if (_dialog.Interlocutor is not Trader trader)
                throw new Exception("Tried trading with a non-trader character");
            
            _rootScreen.OpenBuyScreen(trader);
        }
        _dialogScreen.DrawDialog();
    }

    private void CloseDialog()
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
        _dialogScreen.IsVisible = false;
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
        
        if (keyboard.KeysPressed.Any(x => x.Key >= Keys.D1 && x.Key <= Keys.D9))
        {
            int choiceIndex = keyboard.KeysPressed.Min(x => (int)x.Key) - (int)Keys.D1;
            if (_dialog.CurrentPage.Choices.Count <= choiceIndex)
                return false;

            OnChoiceSelected(_dialog.CurrentPage.Choices[choiceIndex]);
            return true;
        } 
        else if (keyboard.IsKeyPressed(Keys.Escape))
        {
            CloseDialog();
            return true;
        }
        return false;
    }
}

