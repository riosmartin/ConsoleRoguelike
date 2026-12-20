using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CombatTimeModeChangedEventPresenter : EventPresenter<CombatTimeModeChangedEvent>
{
    public CombatTimeModeChangedEventPresenter(Event evt) : base(evt) { }
    public override bool Ended => true;
    public override void Dispose() { }
    public override void Update(TimeSpan delta) { }
    protected override void Start() =>
        _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-combat-time-switch"));
}
