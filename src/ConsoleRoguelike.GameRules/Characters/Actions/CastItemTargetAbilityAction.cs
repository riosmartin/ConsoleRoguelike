using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class CastItemTargetAbilityAction : CharacterAction
{
    public ItemTargetAbility Ability { get; }
    public Item TargetItem { get; }

    public CastItemTargetAbilityAction(ItemTargetAbility ability, Item targetItem)
    {
        Ability = ability ?? throw new ArgumentNullException(nameof(ability));
        TargetItem = targetItem;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Ability.Cast(performer, TargetItem, world, eventBag);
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

        if (performer is Humanoid humanoid && !humanoid.HasItem(TargetItem))
            return new ItemNotFoundResult(TargetItem);

        return Ability.ValidateCasting(performer, TargetItem, world);
    }

    public bool ConsumesTurn => Ability.ConsumesTurn;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>(Ability.AbilityCosts);
    }
}