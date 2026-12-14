using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterFailedToStealItemsEventPresenter : EventPresenter<CharacterFailedToStealItemsEvent>
{
    public CharacterFailedToStealItemsEventPresenter(Event evt) : base(evt)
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
            TileInhabitantIdentity targetIdentity = GameIdentities.Instance.TileInhabitantIdentityProvider.Get(_evt.Target);
            if (_evt.Items.Count > 1)
            {
                _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-items-steal-failed", ("count", _evt.Items.Count), ("target", targetIdentity.GetLocalizedName())));
            }
            else
            {
                ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(_evt.Items.First());
                _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-item-steal-failed", ("item", itemIdentity.GetLocalizedFullName(_evt.Items.First())), ("target", targetIdentity.GetLocalizedName())));
            }
                
        }

    }
}