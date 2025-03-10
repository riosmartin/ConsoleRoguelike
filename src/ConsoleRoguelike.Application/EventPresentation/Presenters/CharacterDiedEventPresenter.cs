using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterDiedEventPresenter : EventPresenter<CharacterDiedEvent>
{
    public CharacterDiedEventPresenter(Event evt) : base(evt)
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
        _rootScreen.MapScreen.RemoveInhabitant(_evt.Character);
        _rootScreen.LogScreen.PrintMessage($"{_evt.Character.Name} died!");
    }
}