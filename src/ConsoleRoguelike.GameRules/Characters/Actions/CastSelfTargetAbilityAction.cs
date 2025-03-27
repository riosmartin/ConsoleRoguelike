using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class CastSelfTargetAbilityAction : CharacterAction
{
    public SelfTargetAbility Ability { get; private set; }
    public Dictionary<CharacterResource, int> ActionCosts { get; private set;  }

    public CastSelfTargetAbilityAction(SelfTargetAbility ability)
    {
        Ability = ability ?? throw new ArgumentNullException(nameof(ability));
        ActionCosts = new Dictionary<CharacterResource, int> { { CharacterResource.Sp, 1} };
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Ability.Cast(performer, world, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        return Ability.ValidateCasting(performer, world);
    }
}