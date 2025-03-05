using ConsoleRoguelike.GameRules.Events;
using GameRules.Events;

namespace Presentation.EventPresentation.Presenters;

public class CharacterSpChangedEventPresenter : EventPresenter<CharacterSpChangedEvent>
{
    public CharacterSpChangedEventPresenter(Event evt) : base(evt)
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
        //_rootScreen.LogScreen.PrintMessage($"Character {_evt.Character.Name} gained {_evt.Delta} (New value {_evt.NewValue})");
    }
}