using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class GameSpeedChangedEventPresenter : EventPresenter<GameSpeedChangedEvent>
{
    public GameSpeedChangedEventPresenter(Event evt) : base(evt)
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
        string text = _evt.ChangedBy == _rootScreen.Session.Hero
            ? GameTexts.Instance.Get("log-speed-by-hero", ("speed", _evt.Speed))
            : GameTexts.Instance.Get("log-speed-by-player", ("player", _evt.ChangedBy.Name), ("speed", _evt.Speed));
        _rootScreen.MainScreen.LogScreen.PrintMessage(text);
    }
}
