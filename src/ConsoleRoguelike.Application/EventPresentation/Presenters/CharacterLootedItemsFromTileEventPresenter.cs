using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterLootedItemsFromTileEventPresenter : EventPresenter<CharacterLootedItemsFromTileEvent>
{
    
    public CharacterLootedItemsFromTileEventPresenter(Event evt) : base(evt)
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
        {
            if (_evt.Items.Count > 1)
                _rootScreen.MainScreen.LogScreen.PrintMessage($"You picked up {_evt.Items.Count} items");
            else
                _rootScreen.MainScreen.LogScreen.PrintMessage($"You picked up a {_evt.Items.First().GetType().Name}");
        }
            
    }
}