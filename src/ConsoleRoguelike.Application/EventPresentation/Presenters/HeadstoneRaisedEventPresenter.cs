using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class HeadstoneRaisedEventPresenter : EventPresenter<HeadstoneRaisedEvent>
{
    public HeadstoneRaisedEventPresenter(Event evt) : base(evt)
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
        _rootScreen.MainScreen.MapScreen.AddInhabitant(_evt.Headstone, _evt.Position);
    }
}