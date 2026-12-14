using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterBoughtItemsEventPresenter : EventPresenter<CharacterBoughtItemsEvent>
{
    public CharacterBoughtItemsEventPresenter(Event evt) : base(evt)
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
                _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-items-bought", ("count", _evt.Items.Count), ("price", _evt.TotalBuyPrice)));
            }
            else
            {
                ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(_evt.Items.First());
                _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-item-bought", ("item", itemIdentity.GetLocalizedFullName(_evt.Items.First())), ("price", _evt.TotalBuyPrice)));
            }
                
        }

    }
}