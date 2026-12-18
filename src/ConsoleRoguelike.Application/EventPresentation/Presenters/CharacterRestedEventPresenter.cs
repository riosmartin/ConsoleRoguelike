using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterRestedEventPresenter : EventPresenter<CharacterRestedEvent>
{
    public CharacterRestedEventPresenter(Event evt) : base(evt)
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
        if (_evt.Character == _rootScreen.Session.Hero)
        {
            _rootScreen.ResetInteraction();
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-rested", ("price", _evt.Price), ("hours", _evt.Hours), ("time", WorldClock.Format(_evt.WakeRound))));
        }
    }
}
