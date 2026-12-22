using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class CastSelfTargetAbilityAction : CharacterAction
{
    public SelfTargetAbility Ability { get; }

    public CastSelfTargetAbilityAction(SelfTargetAbility ability)
    {
        Ability = ability ?? throw new ArgumentNullException(nameof(ability));
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Ability.Cast(performer, world, eventBag);
        if (Ability is CharacterAbility skillAbility && Ability is not StealthToggleAbility)
            performer.StartAbilityCooldown(skillAbility, world.CurrentRound);
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer.GetBuff<Buffs.StaggerBuff>() is { Deferred: false })
            return new InvalidTargetResult();
        if (Ability is CharacterAbility characterAbility && !performer.HasEnoughSkill(characterAbility) && !(Ability is StealthToggleAbility && performer.HasBuff(typeof(Buffs.StealthBuff))))
            return new NotEnoughSkillResult();
        if (Ability is CharacterAbility skillAbility && performer.GetAbilityCooldown(skillAbility, world.CurrentRound) > 0)
            return new AbilityOnCooldownResult();

        return Ability.ValidateCasting(performer, world);
    }

    public bool ConsumesTurn => Ability.ConsumesTurn;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>(Ability.AbilityCosts);
    }
}