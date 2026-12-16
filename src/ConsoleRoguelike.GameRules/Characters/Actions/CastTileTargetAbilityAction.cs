using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class CastTileTargetAbilityAction : CharacterAction
{
    public TileTargetAbility Ability { get; }
    public Point TargetTile { get; }

    public CastTileTargetAbilityAction(TileTargetAbility ability, Point targetTile)
    {
        Ability = ability ?? throw new ArgumentNullException(nameof(ability));
        TargetTile = targetTile;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Ability.Cast(performer, TargetTile, world, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (Ability is CharacterAbility characterAbility && !performer.HasEnoughSkill(characterAbility))
            return new NotEnoughSkillResult();

        if (!world.CanSee(performer, TargetTile))
            return new OutOfLineOfSightResult();

        return Ability.ValidateCasting(performer, TargetTile, world);
    }

    public bool ConsumesTurn => Ability.ConsumesTurn;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>(Ability.AbilityCosts);
    }
}