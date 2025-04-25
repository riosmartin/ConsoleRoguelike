using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterUnequippedItemEventPresenter : EventPresenter<CharacterUnequippedItemEvent>
{
    
    public CharacterUnequippedItemEventPresenter(Event evt) : base(evt)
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
        if (_evt.Character is PlayerCharacter)
            _rootScreen.MainScreen.LogScreen.PrintMessage($"You unequipped {_evt.Item.GetType().Name} off {_evt.BodyPart}");
    }
}