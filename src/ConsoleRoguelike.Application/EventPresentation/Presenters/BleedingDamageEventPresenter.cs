using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class BleedingDamageEventPresenter : EventPresenter<BleedingDamageEvent>
{
    public BleedingDamageEventPresenter(Event evt) : base(evt) { }
    public override bool Ended => true;
    public override void Dispose() { }
    public override void Update(TimeSpan delta) { }

    protected override void Start()
    {
        if (_evt.Character == _rootScreen.Session.Hero)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-bleeding-on-hero", ("damage", _evt.Damage)));
        else if (_evt.SourceId == _rootScreen.Session.Hero.Id)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-bleeding-on-target", ("target", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(_evt.Character)), ("damage", _evt.Damage)));
    }
}
