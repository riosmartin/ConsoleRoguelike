using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Abilities;

public interface ItemTargetAbility : ActiveAbility
{
    public void Cast(Character caster, Item targetItem, World world, EventBag eventBag);
    public ActionResult ValidateCasting(Character caster, Item targetItem, World world);
    public bool ValidateTargetItem(Item targetItem);
}