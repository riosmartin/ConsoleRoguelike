using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterChangedMapEventPresenter : EventPresenter<CharacterChangedMapEvent>
{
    public CharacterChangedMapEventPresenter(Event evt) : base(evt)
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
        _rootScreen.MainScreen.MapScreen.SetMap(_evt.NewMap);

        //Who travels chose to, so it can keep walking. The others were taken along with whatever key they were holding, and are told by whom.
        if (_evt.Character != _rootScreen.Session.Hero)
        {
            _rootScreen.MainScreen.IgnoreHeldKeys();
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-party-taken", ("player", _evt.Character.Name)));
        }
    }
}
