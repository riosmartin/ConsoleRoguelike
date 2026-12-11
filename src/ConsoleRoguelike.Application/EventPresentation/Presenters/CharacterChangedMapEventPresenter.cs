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
    }
}
