using ConsoleRoguelike.Application.Screens.Conversations;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.Actions;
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
    private RestHoursScreen _restHours;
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
        //A choice doesn't know who chose it, so resting is an action of the hero instead of executing it.
        if (choice is RestConversationChoice)
        {
            Rest();
            return;
        }

        //In continuous time the world moves anyway, so what only changes the dialog or the screen doesn't wait for the tick.
        if (_rootScreen.Session.IsContinuous() && !choice.ChangesWorld)
        {
            choice.Execute(_dialog, _world, new EventBag());
            AfterChoiceExecuted(choice);
            return;
        }

        //Saying bye and opening the shop or the stash change nothing in the world, so they don't wait for the hero's turn.
        if (!_rootScreen.Session.IsMyTurn && choice is ByeConversationChoice or TradeConversationChoice or StashConversationChoice)
        {
            AfterChoiceExecuted(choice);
            return;
        }

        _rootScreen.Session.SubmitAction(new ExecuteConversationChoiceAction(_dialog, choice));
    }

    /// <summary>
    /// Follows the dialog the choice was executed on. Played through a server, that is a copy of this one, which got the new page.
    /// A choice from a conversation with someone else, which was left before the answer arrived, changes nothing here.
    /// </summary>
    public void AfterChoiceExecuted(Dialog executedDialog, ConversationChoice choice)
    {
        if (executedDialog.Interlocutor != _dialog.Interlocutor)
            return;

        if (executedDialog != _dialog)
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
        else if (choice is StashConversationChoice)
        {
            if (_dialog.Interlocutor is not Banker banker)
                throw new Exception("Tried opening the stash with a character that isn't a banker");

            _rootScreen.OpenStash(banker);
        }
        _dialogScreen.DrawDialog();
    }

    private void Rest()
    {
        if (_dialog.Interlocutor is not Innkeeper innkeeper)
            throw new Exception("Tried resting with a character that isn't an innkeeper");

        if (innkeeper.RefusesService(_rootScreen.Session.Hero, _world))
            _rootScreen.PrintTradeRefused(innkeeper);
        else if (_restHours is null)
        {
            _restHours = new RestHoursScreen(_world);
            _restHours.Parent = _mainScreen;
            _restHours.Position = new Point((_mainScreen.MapScreen.Width - _restHours.Width) / 2, (_mainScreen.MapScreen.Height - _restHours.Height) / 2);
            _restHours.OnConfirm += hours =>
            {
                CloseRestHours();
                _rootScreen.Session.SubmitAction(new RestAction(innkeeper, hours));
            };
            _restHours.OnBack += CloseRestHours;
            _dialogScreen.IsVisible = false;
        }
    }

    private void CloseRestHours()
    {
        if (_restHours is null)
            return;
        _restHours.IsVisible = false;
        _restHours.Parent = null;
        _restHours = null;
        _dialogScreen.IsVisible = true;
    }

    private void CloseDialog()
    {
        _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
    }

    //The party changes map together, so the speaker can be left behind. It can also die, or stop talking to who is wanted.
    public override void OnWorldUpdated()
    {
        if (!_world.CurrentMap.InhabitantExists(_dialog.Interlocutor))
            CloseDialog();
        else if (_world.CurrentMap.Premises.Any(x => x.Owner == _dialog.Interlocutor.Id && !_world.IsOpen(x)))
        {
            CloseDialog();
            _rootScreen.PrintTradeRefused((Trader)_dialog.Interlocutor);
        }
        else if (_dialog.Interlocutor is TownCrier crier && crier.RefusesToTalk(_rootScreen.Session.Hero, _world))
        {
            CloseDialog();
            _rootScreen.PrintTalkRefused(crier);
        }
        _restHours?.Refresh();
    }

    public override void OnFinishedPresentingEvents()
    {
        //Do nothing
    }

    public override bool AllowsSwitchingTime => false;

    public override void OnStateActivated()
    {
        _rootScreen.Session.CancelQueuedStep();
        _dialogScreen.IsVisible = true;
    }

    public override void OnStateDeactivated()
    {
        CloseRestHours();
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
        if (_restHours is not null)
            return _restHours.ProcessKeyboard(keyboard);
        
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

