using ConsoleRoguelike.Application.Presentation.Identities.Items;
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
        if (_evt.Character == _rootScreen.Session.Hero)
        {
            ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(_evt.Item);
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-item-unequipped", ("item", itemIdentity.GetLocalizedFullName(_evt.Item)), ("bodyPart", GameIdentities.Instance.BodyPartIdentityProvider.Get(_evt.BodyPart).GetLocalizedName())));
        }
            
    }
}