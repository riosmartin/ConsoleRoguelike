using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Demo.Skills.Abilities.Events;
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
        if (_evt.Consumer is Hero)
        {
            ItemIdentity potionIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(_evt.Potion);
            string resourceString = "";

            foreach (CharacterResource manaType in _evt.ManaTypes)
            {
                CharacterResourceIdentity manaTypeIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(manaType);
                resourceString += $"{manaTypeIdentity.GetColoredSymbolString()}";
            }

            _rootScreen.MainScreen.LogScreen.PrintMessage($"You drank a {potionIdentity.Name} and restored {_evt.ManaRestored}{resourceString}");
        }
            
    }
}