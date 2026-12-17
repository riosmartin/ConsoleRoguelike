using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class ConversationChoiceExecutedEventPresenter : EventPresenter<ConversationChoiceExecutedEvent>
{
    public ConversationChoiceExecutedEventPresenter(Event evt) : base(evt)
    {

    }

    public override bool Ended => true;

    public override void Dispose()
    {

    }

    public override void Update(TimeSpan delta)
    {

    }

    protected override void Start()
    {        
        //Every player gets the choices of all of them, but each one is in its own conversation.
        if (_evt.Character == _rootScreen.Session.Hero && _rootScreen.MainScreen.State is DialogState dialogState)
        {
            dialogState.AfterChoiceExecuted(_evt.Dialog, _evt.Choice);
        }
    }
}