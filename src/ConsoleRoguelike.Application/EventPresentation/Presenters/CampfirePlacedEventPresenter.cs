using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CampfirePlacedEventPresenter : EventPresenter<CampfirePlacedEvent>
{
    public CampfirePlacedEventPresenter(Event evt) : base(evt)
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
        _rootScreen.MainScreen.MapScreen.AddInhabitant(_evt.Campfire, _evt.Position);

        if (_evt.Character == _rootScreen.Session.Hero)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-campfire-placed"));
    }
}
