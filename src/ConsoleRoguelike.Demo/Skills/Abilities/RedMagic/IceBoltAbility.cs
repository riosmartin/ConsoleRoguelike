using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;

public class IceBoltAbility : ProjectileAbility, CharacterAbility
{
    public int Range => 6;
    public int Cooldown => 0;
    public bool ConsumesTurn => true;
    public Dictionary<CharacterResource, int> AbilityCosts { get; } = new() { { CharacterResource.RedMana, 3 } };
    public CharacterSkill ParentSkill => CharacterSkill.RedMagic;
    public int MinimumSkillRequired => 10;

    public int GetScaledDamage(Character caster) =>
        (int)(30 * (1f + caster.GetAttribute(CharacterAttribute.Intelligence) / 20f + caster.GetSkill(ParentSkill) / 50f));

    public ActionResult ValidateCasting(Character caster, Point tilePosition, World world)
    {
        Point origin = world.CurrentMap.GetInhabitantPosition(caster);
        if (world.CurrentMap.IsOutOfBounds(tilePosition) || origin == tilePosition)
            return new InvalidTargetResult();
        return origin.Distance(tilePosition) > Range ? new OutOfRangeResult() : new SuccessfulActionResult();
    }

    public void Cast(Character caster, Point tilePosition, World world, EventBag eventBag)
    {
        StealthCombat.BreakStealth(caster, world, eventBag);
        ProjectilePath path = ProjectilePath.Trace(world, world.CurrentMap.GetInhabitantPosition(caster), tilePosition);
        Character target = path.ImpactTarget as Character;
        int eventIndex = eventBag.Events.Count;
        AttackResult result = target?.ReceiveAttack(new Attack(caster, AttackType.Magic, DamageType.Magical,
            GetScaledDamage(caster), 2000, 0, null), world, eventBag);
        eventBag.InsertEvent(new IceBoltAbilityEvent(caster, path.Cells, target, result), eventIndex);
        if (target is not null && result.Type != AttackResultType.Ignored)
        {
            int xp = result.Type == AttackResultType.Hit && result.DamageDealt > 0
                ? SkillExperience.DirectXp : SkillExperience.FailedXp(SkillExperience.DirectXp);
            SkillExperience.Award(caster, ParentSkill, xp, eventBag);
        }
    }
}
