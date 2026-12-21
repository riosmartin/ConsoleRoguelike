using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class CastTileTargetAbilityAction : CharacterAction
{
    public TileTargetAbility Ability { get; }
    public Point TargetTile { get; }

    /// <summary>
    /// Who the performer aimed at, null for nobody. The action is invalid if a player's target isn't there any more (<see cref="World.IsIntendedTarget"/>).
    /// </summary>
    public TileInhabitant IntendedTarget { get; }

    public CastTileTargetAbilityAction(TileTargetAbility ability, Point targetTile, TileInhabitant intendedTarget = null)
    {
        Ability = ability ?? throw new ArgumentNullException(nameof(ability));
        TargetTile = targetTile;
        IntendedTarget = intendedTarget;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Ability.Cast(performer, TargetTile, world, eventBag);
        if (Ability is CharacterAbility skillAbility)
            performer.StartAbilityCooldown(skillAbility, world.CurrentRound);
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer.GetBuff<Buffs.StaggerBuff>() is { Deferred: false })
            return new InvalidTargetResult();
        if (Ability is CharacterAbility characterAbility && !performer.HasEnoughSkill(characterAbility))
            return new NotEnoughSkillResult();
        if (Ability is CharacterAbility skillAbility && performer.GetAbilityCooldown(skillAbility, world.CurrentRound) > 0)
            return new AbilityOnCooldownResult();

        if (Ability.RequiresLineOfSight && !world.CanSee(performer, TargetTile))
            return new OutOfLineOfSightResult();

        ActionResult result = Ability.ValidateCasting(performer, TargetTile, world);
        if (result is not SuccessfulActionResult)
            return result;

        if ((Ability is not ProjectileAbility || IntendedTarget is not null) &&
            !world.IsIntendedTarget(performer, TargetTile, IntendedTarget))
            return new InvalidTargetResult();

        return result;
    }

    public bool ConsumesTurn => Ability.ConsumesTurn;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>(Ability.AbilityCosts);
    }
}