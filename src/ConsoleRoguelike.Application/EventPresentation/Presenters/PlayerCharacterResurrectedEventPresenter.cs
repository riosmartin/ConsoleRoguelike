using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class PlayerCharacterResurrectedEventPresenter : EventPresenter<PlayerCharacterResurrectedEvent>
{
    public PlayerCharacterResurrectedEventPresenter(Event evt) : base(evt)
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
        _rootScreen.MainScreen.MapScreen.RemoveInhabitant(_evt.Headstone);
        _rootScreen.MainScreen.MapScreen.AddInhabitant(_evt.Resurrected, _evt.Position);
        _rootScreen.MainScreen.LogScreen.PrintMessage($"{GameIdentities.Instance.TileInhabitantIdentityProvider.GetFullName(_evt.Performer)} resurrected {GameIdentities.Instance.TileInhabitantIdentityProvider.GetFullName(_evt.Resurrected)}!");
    }
}