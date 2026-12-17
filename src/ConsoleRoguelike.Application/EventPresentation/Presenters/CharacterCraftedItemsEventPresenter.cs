using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterCraftedItemsEventPresenter : EventPresenter<CharacterCraftedItemsEvent>
{
    public CharacterCraftedItemsEventPresenter(Event evt) : base(evt)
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
        if (_evt.Character != _rootScreen.Session.Hero)
            return;

        foreach (Item product in _evt.Products)
        {
            ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(product);
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-item-crafted", ("item", itemIdentity.GetLocalizedFullName(product))));
        }
    }
}
