using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class BerrycraftAbilityEventPresenter : EventPresenter<BerrycraftAbilityEvent>
{
    public BerrycraftAbilityEventPresenter(Event evt) : base(evt)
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
            ItemIdentity berryIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(_evt.CreatedBerry);
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-berrycraft", ("item", berryIdentity.GetLocalizedName())));
        }
    }
}