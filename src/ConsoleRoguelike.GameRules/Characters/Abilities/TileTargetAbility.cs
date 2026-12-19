using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Abilities;

public interface TileTargetAbility : ActiveAbility
{
    public int Range { get; }
    public bool RequiresLineOfSight => true;
    public void Cast(Character caster, Point tilePosition, World world, EventBag eventBag);
    public ActionResult ValidateCasting(Character caster, Point tilePosition, World world);
}