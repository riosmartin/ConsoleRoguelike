using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Abilities;

public interface SelfTargetAbility : ActiveAbility
{
    public void Cast(Character caster, World world, EventBag eventBag);
    public ActionResult ValidateCasting(Character caster, World world);
}