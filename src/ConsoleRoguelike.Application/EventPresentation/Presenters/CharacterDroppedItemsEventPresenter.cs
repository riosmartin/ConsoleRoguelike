using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterDroppedItemsEventPresenter : EventPresenter<CharacterDroppedItemsEvent>
{
    
    public CharacterDroppedItemsEventPresenter(Event evt) : base(evt)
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
        if (_evt.Character == _rootScreen.Session.Hero)
        {
            if (_evt.Items.Count > 1)
            {
                _rootScreen.MainScreen.LogScreen.PrintMessage($"You dropped {_evt.Items.Count} items");
            }
            else
            {
                ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(_evt.Items.First());
                _rootScreen.MainScreen.LogScreen.PrintMessage($"You dropped a {itemIdentity.GetFullNameWithSymbol(_evt.Items.First())}");
            }
                
        }
            
    }
}