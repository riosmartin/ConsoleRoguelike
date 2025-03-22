using ConsoleRoguelike.GameRules.Characters.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class SelfHealingAbilityEventPresenter : EventPresenter<SelfHealingAbilityEvent>
{
    public SelfHealingAbilityEventPresenter(Event evt) : base(evt)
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
        _rootScreen.MainScreen.LogScreen.PrintMessage($"{_evt.Caster.Name} casted SelfHealAbility on {_evt.Caster.Name}, healing {_evt.HealingResult.HealingApplied} HP");
    }
}