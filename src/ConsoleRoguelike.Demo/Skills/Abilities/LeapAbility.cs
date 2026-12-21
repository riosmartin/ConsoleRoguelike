using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Skills.Abilities;

public class LeapAbility : TileTargetAbility, CharacterAbility
{
    public CharacterSkill ParentSkill => CharacterSkill.Athletics;
    public int MinimumSkillRequired => 20;
    public int Range => 4;
    public bool RequiresLineOfSight => false;
    public int Cooldown => 10;
    public bool ConsumesTurn => true;
    public Dictionary<CharacterResource, int> AbilityCosts { get; } = new();

    public ActionResult ValidateCasting(Character caster, Point tilePosition, World world)
    {
        if (caster.GetBuff<ConsoleRoguelike.GameRules.Characters.Buffs.HamstringBuff>() is { Deferred: false })
            return new InvalidTargetResult();
        if (world.CurrentMap.GetInhabitantPosition(caster).Distance(tilePosition) > Range)
            return new OutOfRangeResult();
        if (!MobilityAbilityRules.CanLand(world, tilePosition) || !CanCross(world, world.CurrentMap.GetInhabitantPosition(caster), tilePosition))
            return new InvalidTargetResult();
        return new SuccessfulActionResult();
    }

    private static bool CanCross(World world, Point origin, Point destination)
    {
        int steps = Math.Max(Math.Abs(destination.X - origin.X), Math.Abs(destination.Y - origin.Y));
        for (int i = 1; i < steps; i++)
        {
            Point point = new Point(origin.X + (int)Math.Round((destination.X - origin.X) * i / (double)steps),
                origin.Y + (int)Math.Round((destination.Y - origin.Y) * i / (double)steps));
            Tile tile = world.CurrentMap.GetTile(point);
            if (tile is Tile.Door or Tile.WoodenDoor or Tile.ClosedDoor or Tile.ClosedWoodenDoor ||
                (!tile.IsWalkable() && tile is not (Tile.Water or Tile.Boulder or Tile.DenseUnderbrush or Tile.Hedge)))
                return false;
            if (world.CurrentMap.Premises.Any(x => x.Contains(point) && !world.IsOpen(x)))
                return false;
        }
        return true;
    }

    public void Cast(Character caster, Point tilePosition, World world, EventBag eventBag)
        => MobilityAbilityRules.Move(caster, tilePosition, world, eventBag);
}