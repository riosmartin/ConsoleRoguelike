using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class IceBoltAbilityEventPresenter : EventPresenter<IceBoltAbilityEvent>
{
    private readonly ProjectileFlightPresentation _flight;

    public IceBoltAbilityEventPresenter(Event evt) : base(evt)
    {
        _flight = new ProjectileFlightPresentation(_evt.Path, 15, Color.Cyan);
    }

    public override bool Ended => _flight.Ended;
    protected override void Start() => _flight.Start(_rootScreen.MainScreen.MapScreen);
    public override void Update(TimeSpan delta) => _flight.Update(delta);

    public override void Dispose()
    {
        _flight.Dispose();
        if (_evt.Caster == _rootScreen.Session.Hero || _evt.Target == _rootScreen.Session.Hero)
        {
            string message = _evt.Target is null
                ? GameTexts.Instance.Get("log-ice-bolt-impact")
                : GameTexts.Instance.Get(_evt.AttackResult.Type == ConsoleRoguelike.GameRules.Combat.AttackResultType.Hit ? "log-ice-bolt-hit" : "log-ice-bolt-miss",
                    ("target", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(_evt.Target)), ("damage", _evt.AttackResult.DamageDealt));
            _rootScreen.MainScreen.LogScreen.PrintMessage(message);
        }
    }
}
