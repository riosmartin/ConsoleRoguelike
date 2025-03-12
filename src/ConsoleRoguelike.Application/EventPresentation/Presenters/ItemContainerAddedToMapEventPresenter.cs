using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class ItemContainerAddedToMapEventPresenter : EventPresenter<ItemContainerAddedToMapEvent>
{
    
    public ItemContainerAddedToMapEventPresenter(Event evt) : base(evt)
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
        _rootScreen.MainScreen.MapScreen.AddItemContainer(_evt.Position, _evt.ItemContainer);
    }
}