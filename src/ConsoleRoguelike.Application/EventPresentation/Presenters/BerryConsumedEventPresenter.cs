using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Demo.Items.Events;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class BerryConsumedEventPresenter : EventPresenter<BerryConsumedEvent>
{
    public BerryConsumedEventPresenter(Event evt) : base(evt)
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
        if (_evt.Consumer == _rootScreen.Session.Hero)
        {
            ItemIdentity berryIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(_evt.Berry);
            CharacterResourceIdentity manaTypeIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(_evt.ManaType);

            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-berry-eaten", ("item", berryIdentity.GetLocalizedName()), ("mana", _evt.ManaRestored), ("manaSymbol", manaTypeIdentity.GetColoredSymbolString()), ("food", _evt.FoodRestored)));       
        }
    }
}