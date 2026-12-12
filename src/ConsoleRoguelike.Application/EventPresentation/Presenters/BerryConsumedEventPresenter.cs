using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Demo.Items.Events;
using ConsoleRoguelike.GameRules.Characters;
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
            CharacterResourceIdentity foodIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.Food);
            string manaSymbol = $"{manaTypeIdentity.GetColoredSymbolString()}";
            string foodSymbol = $"{foodIdentity.GetColoredSymbolString()}";

            _rootScreen.MainScreen.LogScreen.PrintMessage($"You ate a {berryIdentity.Name} and restored {_evt.ManaRestored}{manaSymbol} and {_evt.FoodRestored}{foodSymbol}");       
        }
    }
}