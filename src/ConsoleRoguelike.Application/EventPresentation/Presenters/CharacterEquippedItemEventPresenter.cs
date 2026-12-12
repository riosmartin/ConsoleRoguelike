using ConsoleRoguelike.Application.Presentation.Identities.Items;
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
        if (_evt.Character == _rootScreen.Session.Hero)
        {
            ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(_evt.Item);
            _rootScreen.MainScreen.LogScreen.PrintMessage($"You equipped {itemIdentity.GetFullNameWithSymbol(_evt.Item)} on {_evt.BodyPart}");
        }
            
    }
}