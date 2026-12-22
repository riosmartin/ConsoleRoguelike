using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Skills.Abilities;

public class ShadowstepAbility : TileTargetAbility, CharacterAbility
{
    public CharacterSkill ParentSkill => CharacterSkill.Sneaking;
    public int MinimumSkillRequired => 20;
    public int Range => 4;
    public int Cooldown => 15;
    public bool ConsumesTurn => true;
    public Dictionary<CharacterResource, int> AbilityCosts { get; } = new();

    private static Point? Destination(Character caster, Point target, World world)
    {
        Point origin = world.CurrentMap.GetInhabitantPosition(caster);
        return PointExtensions.NeighborDirections.Select(x => target + x)
            .Where(x => MobilityAbilityRules.CanLand(world, x))
            .OrderByDescending(x => x.Distance(origin)).ThenBy(x => x.X).ThenBy(x => x.Y)
            .Select(x => (Point?)x).FirstOrDefault();
    }

    public ActionResult ValidateCasting(Character caster, Point tilePosition, World world)
    {
        if (caster.GetBuff<ConsoleRoguelike.GameRules.Characters.Buffs.HamstringBuff>() is { Deferred: false })
            return new InvalidTargetResult();
        if (world.CurrentMap.GetInhabitantPosition(caster).Distance(tilePosition) > Range)
            return new OutOfRangeResult();
        if (world.CurrentMap.GetInhabitantAt(tilePosition) is not Character target || target == caster ||
            !world.IsVisibleToPartyOrObserver(caster, target) || Destination(caster, tilePosition, world) is null)
            return new InvalidTargetResult();
        return new SuccessfulActionResult();
    }

    public void Cast(Character caster, Point tilePosition, World world, EventBag eventBag)
    {
        Character target = (Character)world.CurrentMap.GetInhabitantAt(tilePosition);
        MobilityAbilityRules.Move(caster, Destination(caster, tilePosition, world).Value, world, eventBag);
        if (caster.IsHostileTo(target, world) || target.IsHostileTo(caster, world) || caster.IsEnemy(target))
            new MeleeAttackAction(tilePosition, target).Perform(caster, world, eventBag, null, 20, 20, true);
        world.RefreshStealth();
    }
}