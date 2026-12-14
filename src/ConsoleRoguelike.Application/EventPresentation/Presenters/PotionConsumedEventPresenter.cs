using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Demo.Items.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class PotionConsumedEventPresenter : EventPresenter<PotionConsumedEvent>
{
    public PotionConsumedEventPresenter(Event evt) : base(evt)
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
            ItemIdentity potionIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(_evt.Potion);
            string resourceString = "";

            foreach (CharacterResource manaType in _evt.ManaTypes)
            {
                CharacterResourceIdentity manaTypeIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(manaType);
                resourceString += $"{manaTypeIdentity.GetColoredSymbolString()}";
            }

            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-potion-drunk", ("item", potionIdentity.GetLocalizedName()), ("mana", _evt.ManaRestored), ("manaSymbols", resourceString)));
        }
            
    }
}