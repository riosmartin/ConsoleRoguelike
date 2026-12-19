using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class PassiveAbilityChangedEventPresenter : EventPresenter<PassiveAbilityChangedEvent>
{
    public PassiveAbilityChangedEventPresenter(Event evt) : base(evt) { }

    public override bool Ended => true;
    public override void Dispose() { }
    public override void Update(TimeSpan delta) { }

    protected override void Start()
    {
        if (_evt.Character != _rootScreen.Session.Hero)
            return;

        string name = GameIdentities.Instance.AbilityIdentityProvider.Get(_evt.Ability).Name;
        string key = _evt.Active ? "log-passive-activated" : "log-passive-deactivated";
        _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get(key, ("ability", name)));
    }
}