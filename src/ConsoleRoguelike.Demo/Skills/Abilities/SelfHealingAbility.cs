using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Skills.Abilities;

public class SelfHealingAbility : SelfTargetAbility, CharacterAbility
{
    public int Cooldown => 5;
    public Dictionary<CharacterResource, int> AbilityCosts { get; private set; }
    public CharacterSkill ParentSkill { get; private set; }
    public int MinimumSkillRequired { get; private set; }

    public SelfHealingAbility()
    {
        AbilityCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 1 } };
        ParentSkill = CharacterSkill.GreenMagic;
        MinimumSkillRequired = 10;
    }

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