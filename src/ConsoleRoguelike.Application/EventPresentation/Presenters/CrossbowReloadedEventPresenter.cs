using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CrossbowReloadedEventPresenter : EventPresenter<CrossbowReloadedEvent>
{
    public CrossbowReloadedEventPresenter(Event evt) : base(evt) { }
    public override bool Ended => true;
    public override void Dispose() { }
    public override void Update(TimeSpan delta) { }

    protected override void Start()
    {
        if (_evt.Character == _rootScreen.Session.Hero)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-crossbow-reloaded"));
    }
}
