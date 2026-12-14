using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Demo.Skills.Abilities.Events;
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
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-rotting-feast", ("item", itemIdentity.GetLocalizedName()), ("healing", _evt.TotalHealing)));
        }
    }
}