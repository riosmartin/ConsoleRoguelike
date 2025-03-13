using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterEquippedItemEventPresenter : EventPresenter<CharacterEquippedItemEvent>
{
    
    public CharacterEquippedItemEventPresenter(Event evt) : base(evt)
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
        if (_evt.Character is Hero)
            _rootScreen.MainScreen.LogScreen.PrintMessage($"You equipped {_evt.Item.GetType().Name} on {_evt.BodyPart}");
    }
}