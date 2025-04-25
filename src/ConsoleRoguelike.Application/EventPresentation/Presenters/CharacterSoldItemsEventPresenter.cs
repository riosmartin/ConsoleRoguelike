using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterSoldItemsEventPresenter : EventPresenter<CharacterSoldItemsEvent>
{
    public CharacterSoldItemsEventPresenter(Event evt) : base(evt)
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
                _rootScreen.MainScreen.LogScreen.PrintMessage($"You sold {_evt.Items.Count} items for ${_evt.TotalSellPrice}");
            else
                _rootScreen.MainScreen.LogScreen.PrintMessage($"You sold a {_evt.Items.First().GetType().Name} for ${_evt.TotalSellPrice}");
        }

    }
}