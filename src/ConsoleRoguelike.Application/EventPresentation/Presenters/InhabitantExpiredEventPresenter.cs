using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class InhabitantExpiredEventPresenter : EventPresenter<InhabitantExpiredEvent>
{
    public InhabitantExpiredEventPresenter(Event evt) : base(evt)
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
        _rootScreen.MainScreen.MapScreen.RemoveInhabitant(_evt.Inhabitant);
    }
}
