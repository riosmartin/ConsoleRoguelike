using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class CastItemTargetAbilityAction : CharacterAction
{
    public ItemTargetAbility Ability { get; private set; }
    public Item TargetItem { get; private set; }
    public Dictionary<CharacterResource, int> ActionCosts { get; private set;  }

    public CastItemTargetAbilityAction(ItemTargetAbility ability, Item targetItem)
    {
        Ability = ability ?? throw new ArgumentNullException(nameof(ability));
        ActionCosts = new Dictionary<CharacterResource, int>(ability.AbilityCosts);
        TargetItem = targetItem;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Ability.Cast(performer, TargetItem, world, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        return Ability.ValidateCasting(performer, TargetItem, world);
    }
}