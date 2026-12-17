using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CampfirePutOutEventPresenter : EventPresenter<CampfirePutOutEvent>
{
    public CampfirePutOutEventPresenter(Event evt) : base(evt)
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
        _rootScreen.MainScreen.MapScreen.RemoveInhabitant(_evt.Campfire);

        if (_evt.Character == _rootScreen.Session.Hero)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-campfire-put-out"));
    }
}
