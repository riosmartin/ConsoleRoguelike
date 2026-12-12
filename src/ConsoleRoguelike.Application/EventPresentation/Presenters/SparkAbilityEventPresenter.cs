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
            _rootScreen.MainScreen.LogScreen.PrintMessage($"You casted Spark on {GameIdentities.Instance.TileInhabitantIdentityProvider.GetFullName(_evt.Target)} dealing {_evt.AttackResult.DamageDealt} dmg");
    }
}
