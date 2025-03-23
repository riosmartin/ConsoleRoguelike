using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Skills.Abilities;

public class SelfHealingAbility : SelfTargetAbility
{
    public int Cooldown => throw new NotImplementedException();

    public Dictionary<CharacterResource, int> AbilityCosts { get; private set; }

    public void Cast(Character caster, World world, EventBag eventBag)
    {
        HealingResult healingResult = caster.ReceiveHealing(new Healing(6), world, eventBag);
        eventBag.AddEvent(new SelfHealingAbilityEvent(caster, healingResult));
    }

    public ActionResult ValidateCasting(Character caster, World world)
    {
        if (caster.GetResourceCurrentValue(CharacterResource.Hp) == caster.GetResourceMaxValue(CharacterResource.Hp))
            return new HealthAlreadyFullResult();

        return new SuccessfulActionResult();
    }
}