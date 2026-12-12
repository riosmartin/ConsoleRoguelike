using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class RottingFeastAbilityEventPresenter : EventPresenter<RottingFeastAbilityEvent>
{
    public RottingFeastAbilityEventPresenter(Event evt) : base(evt)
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
        if (_evt.Caster == _rootScreen.Session.Hero)
        {
            ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(_evt.TargetItem);
            CharacterResourceIdentity hpIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.Hp);
            _rootScreen.MainScreen.LogScreen.PrintMessage($"You withered a {itemIdentity.Name} and regained {_evt.TotalHealing}{hpIdentity.GetColoredSymbolString()}!");
        }
    }
}