using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class RangedProjectileEventPresenter : EventPresenter<RangedProjectileEvent>
{
    // A centered dot is legible in the game font regardless of the direction of flight.
    private readonly ProjectileFlightPresentation _flight;

    public RangedProjectileEventPresenter(Event evt) : base(evt)
    {
        _flight = new ProjectileFlightPresentation(_evt.Path, 249, Color.Wheat);
    }

    public override bool Ended => _flight.Ended;
    protected override void Start() => _flight.Start(_rootScreen.MainScreen.MapScreen);
    public override void Update(TimeSpan delta) => _flight.Update(delta);

    public override void Dispose()
    {
        _flight.Dispose();
        if (_evt.Attacker == _rootScreen.Session.Hero && !_evt.ReachesTarget)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get(_evt.HitsObstacle
                ? "log-projectile-obstacle" : "log-projectile-ground"));
    }
}
