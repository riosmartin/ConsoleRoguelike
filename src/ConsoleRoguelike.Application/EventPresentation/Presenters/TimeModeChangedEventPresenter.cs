using ConsoleRoguelike.Application.Presentation.Identities.TimeModes;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class TimeModeChangedEventPresenter : EventPresenter<TimeModeChangedEvent>
{
    public TimeModeChangedEventPresenter(Event evt) : base(evt)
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
        TimeModeIdentity identity = GameIdentities.Instance.TimeModeIdentityProvider.Get(_evt.TimeMode);
        string text = _evt.ChangedBy == _rootScreen.Session.Hero ? identity.GetSwitchedByHeroText() : identity.GetSwitchedByPlayerText(_evt.ChangedBy.Name);
        _rootScreen.MainScreen.LogScreen.PrintMessage(text);
    }
}
