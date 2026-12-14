using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class SparkAbilityEventPresenter : EventPresenter<SparkAbilityEvent>
{
    public SparkAbilityEventPresenter(Event evt) : base(evt)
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
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-spark", ("target", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(_evt.Target)), ("damage", _evt.AttackResult.DamageDealt)));
    }
}
