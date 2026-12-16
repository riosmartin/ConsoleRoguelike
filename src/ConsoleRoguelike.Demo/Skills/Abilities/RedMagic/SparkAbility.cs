using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;

public class SparkAbility : TileTargetAbility, CharacterAbility
{
    public int Range => 3;
    public int Cooldown => 0;
    public bool ConsumesTurn => true;
    public Dictionary<CharacterResource, int> AbilityCosts { get; private set; }
    public Dictionary<CharacterSkill, int> RequiredSkills { get; private set; }
    public CharacterSkill ParentSkill { get; private set; }
    public int MinimumSkillRequired { get; private set; }

    public SparkAbility()
    {
        AbilityCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.RedMana, 1 } };
        ParentSkill = CharacterSkill.RedMagic;
        MinimumSkillRequired = 1;
    }

    public int GetScaledDamage(Character caster)
    {
        return (int)(20 * (1f + caster.GetAttribute(CharacterAttribute.Intelligence) / 20f + caster.GetSkill(ParentSkill) / 50f));
    }

    public void Cast(Character caster, Point tilePosition, World world, EventBag eventBag)
    {
        TileInhabitant target = world.CurrentMap.GetInhabitantAt(tilePosition);
        int eventIndex = eventBag.Events.Count;
        AttackResult attackResult = target.ReceiveAttack(new Attack(caster, AttackType.Magic, DamageType.Magical, GetScaledDamage(caster), 2000, 0, null), world, eventBag);
        eventBag.InsertEvent(new SparkAbilityEvent(caster, target, attackResult), eventIndex);
    }

    public ActionResult ValidateCasting(Character caster, Point tilePosition, World world)
    {
        Point casterPosition = world.CurrentMap.GetInhabitantPosition(caster);
        if (casterPosition.Distance(tilePosition) > Range)
            return new OutOfRangeResult();

        TileInhabitant target = world.CurrentMap.GetInhabitantAt(tilePosition);

        if (target is null || target is not Character)
            return new InvalidTargetResult();

        return new SuccessfulActionResult();
    }
}