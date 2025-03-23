using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class DealDamageAbilityEventPresenter : EventPresenter<DealDamageAbilityEvent>
{
    public DealDamageAbilityEventPresenter(Event evt) : base(evt)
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
        _rootScreen.MainScreen.LogScreen.PrintMessage($"{_evt.Caster.Name} casted DealDamageAbility on {_evt.Caster.Name}, dealing {_evt.AttackResult.DamageDealt} Dmg");
    }
}